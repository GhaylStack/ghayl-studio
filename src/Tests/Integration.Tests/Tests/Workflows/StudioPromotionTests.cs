using System.Security.Cryptography;
using GhaylStudio.Modules.Workflows.Contracts.v1;
using Integration.Tests.Infrastructure;
using Integration.Tests.Infrastructure.Extensions;
using Microsoft.Extensions.Configuration;
using P = GhaylStudio.Modules.Workflows.Contracts.WorkflowPermissions;

namespace Integration.Tests.Tests.Workflows;

public sealed partial class WorkflowTests
{
    [Fact]
    public async Task Studio_signed_promotion_checks_local_review_scope_tenant_and_retries()
    {
        using var admin = await _auth.CreateRootAdminClientAsync();
        var from = await NewUnitAsync(admin);
        var to = await NewUnitAsync(admin);
        var (reviewerId, email) = await _scenario.CreateUserAsync(admin, P.Approve);
        await ScopeAsync(admin, from, reviewerId, P.Approve);
        using var reviewer = await _auth.CreateAuthenticatedClientAsync(email, TestConstants.DefaultPassword);
        var path = await PathAsync(admin, from, reviewerId, preventSelf: true);
        var target = await PathAsync(admin, to, reviewerId, preventSelf: true);
        var config = factory.Services.GetRequiredService<IConfiguration>();
        using var signer = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var source = $"Studio:Units:{from:D}:";
        var dest = $"Studio:Units:{to:D}:";
        var settings = new Dictionary<string, string>
        {
            [source + "Tenant"] = TestConstants.RootTenantId,
            [source + "Environment"] = "dev",
            [source + "SigningKey"] = Convert.ToBase64String(signer.ExportPkcs8PrivateKey()),
            [dest + "Tenant"] = TestConstants.RootTenantId,
            [dest + "Environment"] = "staging",
            [dest + "TrustedOrigin"] = "dev",
            [dest + "TrustedUnit"] = from.ToString(),
            [dest + "VerifyKey"] = Convert.ToBase64String(signer.ExportSubjectPublicKeyInfo()),
            [dest + "Sources:zones:Kind"] = "Https",
            [dest + "Sources:zones:Endpoint"] = "https://example.test/catalog",
            [dest + "Sources:zones:Address"] = IPAddress.Loopback.ToString()
        };
        try
        {
            foreach (var pair in settings) config[pair.Key] = pair.Value;
            var definition = new CreateIntakeCommand(path, Guid.NewGuid(), "Rooms", null,
                [new StudioField("Room", "قاعة", "text", null, "room")]);
            var request = await PostAsync(admin, "studio", definition);
            var form = (await admin.GetFromJsonAsync<List<IntakeDto>>($"{Base}/studio?requestId={request}"))!.Single();
            var export = $"{Base}/studio/export?formId={form.Id}";
            (await admin.GetAsync(export)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
            (await ActAsync(admin, request, 1, "Submit")).EnsureSuccessStatusCode();
            (await ActAsync(reviewer, request, 3, "Approve")).EnsureSuccessStatusCode();
            (await reviewer.GetAsync(export)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
            var bundle = (await admin.GetFromJsonAsync<StudioBundle>(export))!;
            var body = new StudioPromotion(target, bundle);
            const string import = Base + "/studio/import";
            (await reviewer.PostAsJsonAsync(import, body)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
            (await admin.PostAsJsonAsync(import, body with { Bundle = bundle with { Signature = "" } }))
                .StatusCode.ShouldBe(HttpStatusCode.Conflict);
            config[dest + "Tenant"] = "different";
            (await admin.PostAsJsonAsync(import, body)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
            config[dest + "Tenant"] = TestConstants.RootTenantId;
            var id = await PostAsync(admin, "studio/import", body);
            (await PostAsync(admin, "studio/import", body)).ShouldBe(id);
            var draft = await DetailsAsync(admin, id);
            draft.Request.Status.ShouldBe("Draft");
            draft.Request.UnitId.ShouldBe(to);
            draft.History.Single().Comment!.ShouldContain(form.Id.ToString());
            var listing = $"{Base}/studio/sources?versionId={target}";
            (await reviewer.GetAsync(listing)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
            var sources = await admin.GetFromJsonAsync<List<StudioSource>>(listing);
            sources!.Single().ShouldBe(new StudioSource("zones", "Https"));
            const string lookup = Base + "/studio/lookup";
            (await admin.PostAsJsonAsync(lookup, new StudioLookup(target, "unknown"))).StatusCode.ShouldBe(HttpStatusCode.NotFound);
            (await admin.PostAsJsonAsync(lookup, new StudioLookup(target, "zones"))).StatusCode.ShouldBe(HttpStatusCode.Conflict);
            (await admin.PostAsJsonAsync(lookup, new { versionId = target, source = "zones", sql = "ignored" }))
                .StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        }
        finally
        {
            foreach (var key in settings.Keys) config[key] = null;
        }
    }
}
