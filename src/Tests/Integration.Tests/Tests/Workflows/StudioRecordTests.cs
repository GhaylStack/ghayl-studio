using Finbuckle.MultiTenant;
using Finbuckle.MultiTenant.Abstractions;
using GhaylStudio.Framework.Shared.Multitenancy;
using GhaylStudio.Modules.Workflows.Data;
using P = GhaylStudio.Modules.Workflows.Contracts.WorkflowPermissions;
using GhaylStudio.Modules.Workflows.Contracts.v1;
using Integration.Tests.Infrastructure;
using Integration.Tests.Infrastructure.Extensions;

namespace Integration.Tests.Tests.Workflows;

public sealed partial class WorkflowTests
{
    [Fact]
    public async Task Studio_draft_retries_are_atomic_and_foreign_tenants_cannot_access_the_record()
    {
        using var admin = await _auth.CreateRootAdminClientAsync();
        var path = await PathAsync(admin, await NewUnitAsync(admin), await ActorAsync(admin), preventSelf: true);
        var command = new CreateIntakeCommand(path, Guid.NewGuid(), "Synthetic", null, [new StudioField("Asset", "الأصل", "text", null)]);
        var ids = await Task.WhenAll(PostAsync(admin, "studio", command), PostAsync(admin, "studio", command));
        ids[0].ShouldBe(ids[1]);
        var url = $"{Base}/studio?requestId={ids[0]}";
        var rows = await admin.GetFromJsonAsync<List<IntakeDto>>(url);
        rows!.Single().Request.Status.ShouldBe("Draft");
        admin.DefaultRequestHeaders.Add("Idempotency-Key", Guid.NewGuid().ToString("N"));
        (await PostAsync(admin, "studio", command)).ShouldBe(ids[0]);
        (await admin.PostAsJsonAsync($"{Base}/studio", command with { Subject = "Another" }))
            .StatusCode.ShouldBe(HttpStatusCode.Conflict);
        admin.DefaultRequestHeaders.Remove("Idempotency-Key");
        var edit = command with { Subject = "Edited", ExpectedRevision = 1 };
        (await PostAsync(admin, "studio", edit)).ShouldBe(ids[0]);
        (await admin.PostAsJsonAsync($"{Base}/studio", edit with { Subject = "Stale" })).StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await DetailsAsync(admin, ids[0])).History[^1].Action.ShouldBe("Edit");
        (await admin.PostAsJsonAsync($"{Base}/requests", new CreateWorkflowRequestCommand(path, "Spoof", "GhaylStudio", "X")))
            .StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await admin.PostAsJsonAsync($"{Base}/studio", command with { SubmissionKey = Guid.NewGuid(), FormId = rows!.Single().Id,
            Fields = [new StudioField("Asset", "الأصل", "text", "A-1")] })).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var tenant = "wf" + Guid.NewGuid().ToString("N")[..10];
        string email = tenant + "@example.com";
        (await admin.PostAsJsonAsync(TestConstants.TenantsBasePath, new { id = tenant, name = tenant, adminEmail = email,
            adminPassword = TestConstants.DefaultPassword, issuer = tenant })).EnsureSuccessStatusCode();
        await TenantProvisioningWait.WaitForProvisioningAsync(admin, tenant);
        using var other = await _auth.CreateAuthenticatedClientAsync(email, TestConstants.DefaultPassword, tenant);
        (await other.GetAsync(url)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await other.PostAsJsonAsync($"{Base}/studio", command)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Studio_reviewer_can_read_and_approve_only_after_submission()
    {
        using var admin = await _auth.CreateRootAdminClientAsync();
        var unit = await NewUnitAsync(admin);
        var (reviewerId, email) = await _scenario.CreateUserAsync(admin, P.Approve);
        await ScopeAsync(admin, unit, reviewerId, P.Approve);
        using var reviewer = await _auth.CreateAuthenticatedClientAsync(email, TestConstants.DefaultPassword);
        var path = await PathAsync(admin, unit, reviewerId, preventSelf: true);
        var command = new CreateIntakeCommand(path, Guid.NewGuid(), "Synthetic", null, [new StudioField("Asset", "الأصل", "text", null)]);
        var id = await PostAsync(admin, "studio", command);
        var url = $"{Base}/studio?requestId={id}";
        (await reviewer.GetAsync(url)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await ActAsync(admin, id, 1, "Submit")).EnsureSuccessStatusCode();
        var record = (await reviewer.GetFromJsonAsync<List<IntakeDto>>(url))!.Single();
        record.Request.Status.ShouldBe("Pending");
        (await ActAsync(reviewer, id, 3, "Approve")).EnsureSuccessStatusCode();
        (await DetailsAsync(admin, id)).Request.Status.ShouldBe("Approved");
        var entry = command with { SubmissionKey = Guid.NewGuid(), FormId = record.Id,
            Fields = [new StudioField("Asset", "الأصل", "text", "A-1")] };
        var saved = await PostAsync(admin, "studio", entry);
        var data = (await admin.GetFromJsonAsync<List<IntakeDto>>($"{Base}/studio?requestId={saved}"))!.Single();
        data.Fields.Single().Value.ShouldBe("A-1");
        (await admin.PostAsJsonAsync($"{Base}/studio", entry with { SubmissionKey = Guid.NewGuid(),
            Fields = [new StudioField("Changed", "الأصل", "text", "A-1")] })).StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Studio_publication_serializes_editions_and_scopes_register_reads()
    {
        using var admin = await _auth.CreateRootAdminClientAsync();
        var unit = await NewUnitAsync(admin);
        var (reviewerId, email) = await _scenario.CreateUserAsync(admin, P.Approve);
        await ScopeAsync(admin, unit, reviewerId, P.Approve);
        using var reviewer = await _auth.CreateAuthenticatedClientAsync(email, TestConstants.DefaultPassword);
        var path = await PathAsync(admin, unit, reviewerId, preventSelf: true);
        var field = new StudioField("Code", "الرمز", "text", null, "code");
        var command = new CreateIntakeCommand(path, Guid.NewGuid(), "Register", null, [field]);
        async Task<Guid> Queue(CreateIntakeCommand body)
        {
            var id = await PostAsync(admin, "studio", body);
            (await ActAsync(admin, id, 1, "Submit")).EnsureSuccessStatusCode();
            return id;
        }
        var first = await Queue(command);
        (await ActAsync(reviewer, first, 3, "Approve")).EnsureSuccessStatusCode();
        var form = (await admin.GetFromJsonAsync<List<IntakeDto>>($"{Base}/studio?requestId={first}"))!.Single();
        var entry = command with { SubmissionKey = Guid.NewGuid(), FormId = form.Id, Fields = [field with { Value = "00017" }] };
        var saved = await Queue(entry);
        (await ActAsync(reviewer, saved, 3, "Approve")).EnsureSuccessStatusCode();
        var (readerId, address) = await _scenario.CreateUserAsync(admin, P.ReadStudio);
        using var reader = await _auth.CreateAuthenticatedClientAsync(address, TestConstants.DefaultPassword);
        var register = $"{Base}/studio?register=true";
        (await reader.GetFromJsonAsync<List<IntakeDto>>(register))!.ShouldBeEmpty();
        await ScopeAsync(admin, unit, readerId, P.ReadStudio);
        (await reader.GetFromJsonAsync<List<IntakeDto>>(register))!.Single().Fields.Single().Value.ShouldBe("00017");
        (await reader.PostAsJsonAsync($"{Base}/studio", entry)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        var edit = command with { SubmissionKey = Guid.NewGuid(), PreviousId = form.Id, Fields = [field with { English = "Asset" }] };
        (await admin.PostAsJsonAsync($"{Base}/studio", edit with { Fields = [field with { Kind = "date" }] }))
            .StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var required = new StudioField("Date", "التاريخ", "date", null, "date");
        (await admin.PostAsJsonAsync($"{Base}/studio", edit with { Fields = [field, required] }))
            .StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var a = await Queue(edit);
        var b = await Queue(edit with { SubmissionKey = Guid.NewGuid() });
        var comparison = (await reviewer.GetFromJsonAsync<List<IntakeDto>>($"{Base}/studio?requestId={a}&baseline=true"))!.Single();
        comparison.Id.ShouldBe(form.Id);
        comparison.DraftKey.ShouldBeNull();
        (await reader.GetAsync($"{Base}/studio?requestId={a}&baseline=true")).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var results = await Task.WhenAll(ActAsync(reviewer, a, 3, "Approve"), ActAsync(reviewer, b, 3, "Approve"));
        results.Count(r => r.IsSuccessStatusCode).ShouldBe(1);
        results.Count(r => r.StatusCode == HttpStatusCode.Conflict).ShouldBe(1);
        (await admin.PostAsJsonAsync($"{Base}/studio", entry with { SubmissionKey = Guid.NewGuid() }))
            .StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var original = (await reader.GetFromJsonAsync<List<IntakeDto>>(register))!.Single();
        original.Fields.Single().Value.ShouldBe("00017");
        var published = $"{Base}/studio?published=true";
        var second = (await reader.GetFromJsonAsync<List<IntakeDto>>(published))!.Single(r => r.Edition == 2);
        var correction = entry with { FormId = second.Id, PreviousId = original.Id, SubmissionKey = Guid.NewGuid(),
            Fields = [second.Fields.Single() with { Value = "00018" }] };
        var corrected = await Queue(correction);
        (await ActAsync(reviewer, corrected, 3, "Approve")).EnsureSuccessStatusCode();
        (await admin.PostAsJsonAsync($"{Base}/studio", correction with { SubmissionKey = Guid.NewGuid() }))
            .StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var restore = await Queue(command with { PreviousId = second.Id, SubmissionKey = Guid.NewGuid() });
        (await ActAsync(reviewer, restore, 3, "Approve")).EnsureSuccessStatusCode();
        (await reader.GetFromJsonAsync<List<IntakeDto>>(published))!.Single(r => r.Edition == 3).Fields.Single().English.ShouldBe("Code");
        (await reader.GetFromJsonAsync<List<IntakeDto>>(register))!.Single().Fields.Single().Value.ShouldBe("00018");
    }

    [Fact]
    public async Task Studio_filters_units_before_paging_past_101_newer_foreign_forms()
    {
        using var admin = await _auth.CreateRootAdminClientAsync();
        var unit = await NewUnitAsync(admin);
        var other = await NewUnitAsync(admin);
        var actor = await ActorAsync(admin);
        var path = await PathAsync(admin, unit, actor, preventSelf: true);
        var outside = await PathAsync(admin, other, actor, preventSelf: true);
        var (user, email) = await _scenario.CreateUserAsync(admin, P.Request);
        await ScopeAsync(admin, unit, user, P.Request);
        using var client = await _auth.CreateAuthenticatedClientAsync(email, TestConstants.DefaultPassword);
        using var scope = factory.Services.CreateScope();
        var tenant = await scope.ServiceProvider.GetRequiredService<IMultiTenantStore<AppTenantInfo>>().GetAsync("root");
        scope.ServiceProvider.GetRequiredService<IMultiTenantContextSetter>().MultiTenantContext = new MultiTenantContext<AppTenantInfo>(tenant);
        var db = scope.ServiceProvider.GetRequiredService<WorkflowsDbContext>();
        // Synthetic approved fixtures ordered by time. Only the oldest unit has a grant.
        await db.Database.ExecuteSqlAsync($"""
            WITH fixtures AS MATERIALIZED (
                SELECT uuidv7(make_interval(secs => n - 102)) AS request, uuidv7() AS form,
                    CASE WHEN n = 0 THEN {unit} ELSE {other} END AS unit,
                    CASE WHEN n = 0 THEN {path} ELSE {outside} END AS path
                FROM generate_series(0,101) n
            ), inserted AS (
                INSERT INTO workflows."Requests"
                    ("Id","TenantId","VersionId","UnitId","RequesterId","Subject","SourceType","SourceId","Status","Step","Revision","CreatedOnUtc")
                SELECT request,'root',path,unit,{actor},'Scope test','GhaylStudio',form::text,'Approved',0,4,now() FROM fixtures
                RETURNING "Id"
            )
            INSERT INTO workflows."Intakes"
                ("Id","TenantId","RequestId","SubmissionKey","RequesterId","FieldsJson","CreatedOnUtc","CollectionId","Edition")
            SELECT form,'root',request,uuidv7(),{actor},'[]'::jsonb,now(),form,1
            FROM fixtures JOIN inserted ON request = "Id"
            """);
        var forms = (await client.GetFromJsonAsync<List<IntakeDto>>($"{Base}/studio?published=true"))!;
        forms.Single().Request.UnitId.ShouldBe(unit);
        (await client.GetFromJsonAsync<List<IntakeDto>>($"{Base}/studio?published=true&before={forms.Single().Request.Id}"))!.ShouldBeEmpty();
    }

    private async Task AddRegisterRowsAsync(Guid unit, Guid path, Guid actor, Guid form)
    {
        using var scope = factory.Services.CreateScope();
        var tenant = await scope.ServiceProvider.GetRequiredService<IMultiTenantStore<AppTenantInfo>>().GetAsync("root");
        scope.ServiceProvider.GetRequiredService<IMultiTenantContextSetter>().MultiTenantContext = new MultiTenantContext<AppTenantInfo>(tenant);
        var db = scope.ServiceProvider.GetRequiredService<WorkflowsDbContext>();
        // All 26 matching values sort behind 100 newer rows. Every row has the same protected match.
        await db.Database.ExecuteSqlAsync($"""
            WITH fixtures AS MATERIALIZED (
                SELECT uuidv7(make_interval(secs => n - 130)) AS request, uuidv7() AS entry, n
                FROM generate_series(0,125) n
            ), inserted AS (
                INSERT INTO workflows."Requests"
                    ("Id","TenantId","VersionId","UnitId","RequesterId","Subject","SourceType","SourceId","Status","Step","Revision","CreatedOnUtc")
                SELECT request,'root',{path},{unit},{actor},'Equipment','GhaylStudio',entry::text,'Approved',0,4,now() FROM fixtures
                RETURNING "Id"
            )
            INSERT INTO workflows."Intakes"
                ("Id","TenantId","RequestId","SubmissionKey","RequesterId","FieldsJson","CreatedOnUtc","CollectionId","FormId","Edition")
            SELECT entry,'root',request,uuidv7(),{actor},
                jsonb_build_array(
                    jsonb_build_object('English','Asset','Arabic','الأصل','Key','asset','Kind','text','Value',
                        CASE WHEN n < 26 THEN 'Batch-' || n ELSE 'Newer-' || n END),
                    jsonb_build_object('English','Internal','Arabic','داخلي','Key','note','Kind','text',
                        'Value','Batch-hidden','HideFromRegister',true)),
                now(),{form},{form},1
            FROM fixtures JOIN inserted ON request = "Id"
            """);
    }
}
