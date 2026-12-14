using System.Security.Cryptography;
using GhaylStudio.Modules.Workflows.Contracts.v1;
using Integration.Tests.Infrastructure;
using Integration.Tests.Infrastructure.Extensions;
using Microsoft.Extensions.Configuration;
using Npgsql;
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
        var connection = config["DatabaseOptions:ConnectionString"]!;
        var alias = $"Studio{to:N}";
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
            const string lookup = Base + "/studio/lookup";
            var (builderId, address) = await _scenario.CreateUserAsync(admin, P.ManageDefinitions, P.Request);
            await ScopeAsync(admin, from, builderId, P.ManageDefinitions);
            await ScopeAsync(admin, from, builderId, P.Request);
            using var builder = await _auth.CreateAuthenticatedClientAsync(address, TestConstants.DefaultPassword);
            (await builder.GetAsync(export)).EnsureSuccessStatusCode();
            (await builder.PostAsJsonAsync(import, body)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
            (await builder.GetAsync(listing)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
            (await builder.PostAsJsonAsync(lookup, new StudioLookup(target, "zones"))).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
            await ScopeAsync(admin, to, reviewerId, P.Approve);
            (await ActAsync(admin, id, 1, "Submit")).EnsureSuccessStatusCode();
            (await ActAsync(reviewer, id, 3, "Approve")).EnsureSuccessStatusCode();
            var promoted = (await admin.GetFromJsonAsync<List<IntakeDto>>($"{Base}/studio?requestId={id}"))!.Single();
            (await builder.GetAsync($"{Base}/studio/export?formId={promoted.Id}")).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
            (await reviewer.GetAsync(listing)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
            var sources = await admin.GetFromJsonAsync<List<StudioSource>>(listing);
            sources!.Single().ShouldBe(new StudioSource("zones", "Https"));
            (await admin.PostAsJsonAsync(lookup, new StudioLookup(target, "unknown"))).StatusCode.ShouldBe(HttpStatusCode.NotFound);
            (await admin.PostAsJsonAsync(lookup, new StudioLookup(target, "zones"))).StatusCode.ShouldBe(HttpStatusCode.Conflict);
            (await admin.PostAsJsonAsync(lookup, new { versionId = target, source = "zones", sql = "ignored" }))
                .StatusCode.ShouldBe(HttpStatusCode.BadRequest);
            await using var fixture = new NpgsqlConnection(connection);
            await fixture.OpenAsync();
            await using var setup = fixture.CreateCommand();
            setup.CommandText = """
                CREATE SCHEMA studio_lookup;
                CREATE TABLE studio_lookup.options(tenant_id text, unit_id uuid, code text, label_en text, label_ar text);
                """;
            await setup.ExecuteNonQueryAsync();
            try
            {
                setup.CommandText = """
                    INSERT INTO studio_lookup.options VALUES
                    ('root', $1, 'north', 'North', 'شمال'), ('root', $1, 'south', 'South', 'جنوب'),
                    ('other', $1, 'foreign', 'Other', 'آخر'), ('root', $2, 'wrong', 'Wrong unit', 'وحدة أخرى')
                    """;
                setup.Parameters.AddWithValue(to);
                setup.Parameters.AddWithValue(from);
                await setup.ExecuteNonQueryAsync();
                config[dest + "Sources:zones:Kind"] = "Postgres";
                config[dest + "Sources:zones:ConnectionName"] = alias;
                config["ConnectionStrings:" + alias] = connection;
                var response = await admin.PostAsJsonAsync(lookup, new StudioLookup(target, "zones"));
                response.EnsureSuccessStatusCode();
                var choices = await response.Content.ReadFromJsonAsync<StudioChoice[]>();
                choices!.Select(c => c.Key).ShouldBe(["north", "south"]);
            }
            finally
            {
                config[dest + "Sources:zones:ConnectionName"] = null;
                config["ConnectionStrings:" + alias] = null;
                setup.Parameters.Clear();
                setup.CommandText = "DROP TABLE studio_lookup.options; DROP SCHEMA studio_lookup;";
                await setup.ExecuteNonQueryAsync();
            }
        }
        finally
        {
            foreach (var key in settings.Keys) config[key] = null;
        }
    }
}
