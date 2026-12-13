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
        var a = await Queue(edit);
        var b = await Queue(edit with { SubmissionKey = Guid.NewGuid() });
        var results = await Task.WhenAll(ActAsync(reviewer, a, 3, "Approve"), ActAsync(reviewer, b, 3, "Approve"));
        results.Count(r => r.IsSuccessStatusCode).ShouldBe(1);
        results.Count(r => r.StatusCode == HttpStatusCode.Conflict).ShouldBe(1);
        (await admin.PostAsJsonAsync($"{Base}/studio", entry with { SubmissionKey = Guid.NewGuid() }))
            .StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await reader.GetFromJsonAsync<List<IntakeDto>>(register))!.Single().Fields.Single().Value.ShouldBe("00017");
    }
}
