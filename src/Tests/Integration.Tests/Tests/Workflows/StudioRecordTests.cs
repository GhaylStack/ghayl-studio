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
}
