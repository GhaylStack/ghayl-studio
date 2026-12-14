using GhaylStudio.Modules.Workflows.Contracts.v1;
using Integration.Tests.Infrastructure;
using Integration.Tests.Infrastructure.Extensions;
using P = GhaylStudio.Modules.Workflows.Contracts.WorkflowPermissions;

namespace Integration.Tests.Tests.Workflows;

public sealed partial class WorkflowTests
{
    [Fact]
    public async Task Studio_entries_require_the_released_path_and_one_actor_scoped_key()
    {
        using var admin = await _auth.CreateRootAdminClientAsync();
        var unit = await NewUnitAsync(admin);
        var (reviewerId, email) = await _scenario.CreateUserAsync(admin, P.Approve);
        await ScopeAsync(admin, unit, reviewerId, P.Approve);
        using var reviewer = await _auth.CreateAuthenticatedClientAsync(email, TestConstants.DefaultPassword);
        var path = await PathAsync(admin, unit, reviewerId, preventSelf: true);
        var code = new StudioField("Asset", "الأصل", "text", null, "asset");
        var form = new CreateIntakeCommand(path, Guid.NewGuid(), "Assets", null, [code]);
        var request = await PostAsync(admin, "studio", form);
        (await ActAsync(admin, request, 1, "Submit")).EnsureSuccessStatusCode();
        (await ActAsync(admin, request, 3, "Approve")).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await ActAsync(reviewer, request, 3, "Approve")).EnsureSuccessStatusCode();
        var release = await DetailsAsync(admin, request);
        release.History[^1].ActorId.ShouldBe(reviewerId);
        release.History[^1].At.ShouldNotBe(default);
        var id = (await admin.GetFromJsonAsync<List<IntakeDto>>($"{Base}/studio?requestId={request}"))!.Single().Id;
        var body = form with { SubmissionKey = Guid.NewGuid(), FormId = id, Fields = [code with { Value = "00017" }] };
        var different = await PathAsync(admin, unit, reviewerId);
        var foreign = await PathAsync(admin, await NewUnitAsync(admin), reviewerId);
        var endpoint = $"{Base}/studio";
        (await admin.PostAsJsonAsync(endpoint, body with { VersionId = different })).StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await admin.PostAsJsonAsync(endpoint, body with { VersionId = foreign })).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var retries = await Task.WhenAll(PostAsync(admin, "studio", body), PostAsync(admin, "studio", body));
        retries[0].ShouldBe(retries[1]);
        (await admin.PostAsJsonAsync(endpoint, body with { Subject = "Altered" })).StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var other = await PostAsync(admin, "studio", body with { SubmissionKey = Guid.NewGuid() });
        (await ActAsync(admin, retries[0], 1, "Submit")).EnsureSuccessStatusCode();
        await PathAsync(admin, unit, reviewerId, preventSelf: true, family: release.Definition.FamilyId);
        (await admin.PostAsJsonAsync(endpoint, body with { SubmissionKey = Guid.NewGuid() })).StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await ActAsync(admin, other, 1, "Submit")).StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await ActAsync(reviewer, retries[0], 3, "Approve")).StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Studio_typed_fields_survive_rename_reorder_correction_and_restore()
    {
        using var admin = await _auth.CreateRootAdminClientAsync();
        var unit = await NewUnitAsync(admin);
        var (reviewerId, email) = await _scenario.CreateUserAsync(admin, P.Approve);
        await ScopeAsync(admin, unit, reviewerId, P.Approve);
        using var reviewer = await _auth.CreateAuthenticatedClientAsync(email, TestConstants.DefaultPassword);
        var path = await PathAsync(admin, unit, reviewerId, preventSelf: true);
        var code = new StudioField("Asset", "الأصل", "text", null, "asset");
        var date = new StudioField("Date", "التاريخ", "date", null, "date");
        var state = new StudioField("State", "الحالة", "choice", null, "state", true,
            [new("ok", "Ready", "جاهز"), new("bad", "Broken", "تالف")]);
        var form = new CreateIntakeCommand(path, Guid.NewGuid(), "Assets", null, [code, date, state]);
        var endpoint = $"{Base}/studio";
        async Task<IntakeDto> Approve(CreateIntakeCommand body)
        {
            var request = await PostAsync(admin, "studio", body with { SubmissionKey = Guid.NewGuid() });
            (await ActAsync(admin, request, 1, "Submit")).EnsureSuccessStatusCode();
            (await ActAsync(reviewer, request, 3, "Approve")).EnsureSuccessStatusCode();
            return (await admin.GetFromJsonAsync<List<IntakeDto>>($"{endpoint}?requestId={request}"))!.Single();
        }
        (await admin.PostAsJsonAsync(endpoint, form with { Fields = [code, date with { Key = "asset" }] }))
            .StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await admin.PostAsJsonAsync(endpoint, form with { Fields = [code with { Arabic = "" }] }))
            .StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var first = await Approve(form);
        var rename = code with { English = "Code" };
        var edit = form with { PreviousId = first.Id, Fields = [state, rename, date] };
        (await admin.PostAsJsonAsync(endpoint, edit with { Fields = [rename, state] })).StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var pending = await PostAsync(admin, "studio", edit);
        var key = code with { Value = "00017" };
        var inspection = date with { Value = "2028-02-29" };
        var condition = state with { Value = "ok" };
        var row = form with { FormId = first.Id, Fields = [key, inspection, condition] };
        (await admin.PostAsJsonAsync(endpoint, row with { Fields = [key, date with { Value = "2027-02-29" }, condition] }))
            .StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await admin.PostAsJsonAsync(endpoint, row with { Fields = [key, inspection, state with { Value = "other" }] }))
            .StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await admin.PostAsJsonAsync(endpoint, row with { Fields = [.. row.Fields, new StudioField("Extra", "إضافي", "text", "x")] }))
            .StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var original = await Approve(row);
        (await ActAsync(admin, pending, 1, "Submit")).EnsureSuccessStatusCode();
        (await ActAsync(reviewer, pending, 3, "Approve")).EnsureSuccessStatusCode();
        var second = (await admin.GetFromJsonAsync<List<IntakeDto>>($"{endpoint}?requestId={pending}"))!.Single();
        var correction = row with { FormId = second.Id, PreviousId = original.Id,
            Fields = [condition with { Value = "bad" }, rename with { Value = key.Value }, inspection] };
        await Approve(correction);
        (await admin.PostAsJsonAsync(endpoint, correction)).StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var restored = await Approve(form with { PreviousId = second.Id });
        restored.Edition.ShouldBe(3);
        restored.Fields.Select(f => f.Key).ShouldBe(["asset", "date", "state"]);
        var rows = await admin.GetFromJsonAsync<List<IntakeDto>>($"{endpoint}?register=true");
        var current = rows!.Single(r => r.CollectionId == first.Id);
        current.Request.RequesterId.ShouldBe(Guid.Empty);
        current.DraftKey.ShouldBeNull();
        var values = current.Fields.ToDictionary(f => f.Key!, f => f.Value);
        restored.Fields.Select(f => values[f.Key!]).ShouldBe(["00017", "2028-02-29", "bad"]);
    }

    [Fact]
    public async Task Studio_register_omits_protected_values_and_rejects_dependent_disclosure()
    {
        using var admin = await _auth.CreateRootAdminClientAsync();
        var unit = await NewUnitAsync(admin);
        var (reviewerId, email) = await _scenario.CreateUserAsync(admin, P.Approve);
        await ScopeAsync(admin, unit, reviewerId, P.Approve);
        using var reviewer = await _auth.CreateAuthenticatedClientAsync(email, TestConstants.DefaultPassword);
        var (readerId, address) = await _scenario.CreateUserAsync(admin, P.ReadStudio);
        var grant = await OrganizationScenario.PostIdAsync(admin, $"units/{unit}/grants", new
        {
            id = unit, userId = readerId, permission = P.ReadStudio, includeDescendants = false,
            validFromUtc = DateTimeOffset.UtcNow.AddHours(-1)
        });
        using var reader = await _auth.CreateAuthenticatedClientAsync(address, TestConstants.DefaultPassword);
        var path = await PathAsync(admin, unit, reviewerId, preventSelf: true);
        var code = new StudioField("Asset", "الأصل", "text", null, "asset");
        var note = new StudioField("Internal", "داخلي", "text", null, "note", HideFromRegister: true);
        var choice = new StudioField("State", "الحالة", "choice", null, "state", true,
            [new("ok", "Ready", "جاهز"), new("bad", "Broken", "تالف")], HideFromRegister: true);
        var form = new CreateIntakeCommand(path, Guid.NewGuid(), "Assets", null, [code, note]);
        var endpoint = $"{Base}/studio";
        (await admin.PostAsJsonAsync(endpoint, form with { Fields = [choice, code with { WhenField = "state", WhenValue = "ok" }] }))
            .StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        async Task<IntakeDto> Approve(CreateIntakeCommand body)
        {
            var request = await PostAsync(admin, "studio", body with { SubmissionKey = Guid.NewGuid() });
            (await ActAsync(admin, request, 1, "Submit")).EnsureSuccessStatusCode();
            (await ActAsync(reviewer, request, 3, "Approve")).EnsureSuccessStatusCode();
            return (await admin.GetFromJsonAsync<List<IntakeDto>>($"{endpoint}?requestId={request}"))!.Single();
        }
        var release = await Approve(form);
        (await admin.PostAsJsonAsync(endpoint, form with { PreviousId = release.Id, Fields = [code, note with { HideFromRegister = false }] }))
            .StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var row = await Approve(form with { FormId = release.Id, Fields = [code with { Value = "00017" }, note with { Value = "private-sample" }] });
        row.Fields[^1].Value.ShouldBe("private-sample");
        (await reader.GetAsync($"{endpoint}?requestId={row.Request.Id}")).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var raw = await reader.GetStringAsync($"{endpoint}?register=true");
        raw.ShouldNotContain("private-sample");
        (await reader.GetFromJsonAsync<List<IntakeDto>>($"{endpoint}?register=true"))!.Single().Fields.Single().Value.ShouldBe("00017");

        var search = endpoint + "/register/search";
        var filter = new { unitId = unit, collectionId = release.CollectionId, search = "00017", page = 1 };
        using var found = await reader.PostAsJsonAsync(search, filter);
        found.EnsureSuccessStatusCode();
        found.Headers.CacheControl!.NoStore.ShouldBeTrue();
        var payload = await found.Content.ReadAsStringAsync();
        payload.ShouldNotContain("private-sample");
        payload.ShouldNotContain("requesterId");
        payload.ShouldNotContain("draftKey");
        using var document = System.Text.Json.JsonDocument.Parse(payload);
        document.RootElement.GetProperty("total").GetInt64().ShouldBe(1);
        document.RootElement.GetProperty("rows")[0][0].GetProperty("value").GetString().ShouldBe("00017");
        var scoped = new { filter.unitId, filter.collectionId, filter.search, filter.page, fieldKey = "asset" };
        foreach (var (key, term, expected) in new[] { ("asset", "00017", 1), ("asset", "Asset", 0),
            ("note", "private-sample", 0), ("note", "", 0), ("unknown", "", 0) })
        {
            using var response = await reader.PostAsJsonAsync(search, scoped with { fieldKey = key, search = term });
            response.EnsureSuccessStatusCode();
            using var json = System.Text.Json.JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            json.RootElement.GetProperty("total").GetInt64().ShouldBe(expected);
            json.RootElement.GetProperty("rows").GetArrayLength().ShouldBe(expected);
        }
        (await reader.PostAsJsonAsync(search, scoped with { fieldKey = new string('x', 65) }))
            .StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        foreach (var term in new[] { "private-sample", "Internal", "داخلي" })
        {
            using var hidden = await reader.PostAsJsonAsync(search, filter with { search = term });
            hidden.EnsureSuccessStatusCode();
            using var empty = System.Text.Json.JsonDocument.Parse(await hidden.Content.ReadAsStringAsync());
            empty.RootElement.GetProperty("total").GetInt64().ShouldBe(0);
            empty.RootElement.GetProperty("rows").GetArrayLength().ShouldBe(0);
        }
        (await reader.PostAsJsonAsync(search, filter with { page = 0 })).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await reader.PostAsJsonAsync(search, filter with { search = new string('x', 201) })).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await reviewer.PostAsJsonAsync(search, filter)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await reader.PostAsJsonAsync(search, filter with { unitId = await NewUnitAsync(admin) })).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await reader.PostAsJsonAsync(search, new { unitId = unit, collectionId = release.CollectionId, page = "two" }))
            .StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        await AddRegisterRowsAsync(unit, path, await ActorAsync(admin), release.Id);
        var batch = filter with { search = "Batch-" };
        using var next = await reader.PostAsJsonAsync(search, batch with { page = 2 });
        next.EnsureSuccessStatusCode();
        using var results = System.Text.Json.JsonDocument.Parse(await next.Content.ReadAsStringAsync());
        results.RootElement.GetProperty("total").GetInt64().ShouldBe(26);
        results.RootElement.GetProperty("rows").GetArrayLength().ShouldBe(1);
        results.RootElement.GetProperty("rows")[0][0].GetProperty("value").GetString().ShouldBe("Batch-0");
        (await admin.PostAsync($"/api/v1/organizations/units/{unit}/grants/{grant}/revoke", null)).EnsureSuccessStatusCode();
        (await reader.PostAsJsonAsync(search, batch)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Studio_references_require_an_owned_approved_row_in_the_selected_collection_and_unit()
    {
        using var admin = await _auth.CreateRootAdminClientAsync();
        var unit = await NewUnitAsync(admin);
        var otherUnit = await NewUnitAsync(admin);
        var (reviewerId, email) = await _scenario.CreateUserAsync(admin, P.Approve);
        await ScopeAsync(admin, unit, reviewerId, P.Approve);
        using var reviewer = await _auth.CreateAuthenticatedClientAsync(email, TestConstants.DefaultPassword);
        var (operatorId, address) = await _scenario.CreateUserAsync(admin, P.Request);
        await ScopeAsync(admin, unit, operatorId, P.Request);
        using var requester = await _auth.CreateAuthenticatedClientAsync(address, TestConstants.DefaultPassword);
        var path = await PathAsync(admin, unit, reviewerId, preventSelf: true);
        var otherPath = await PathAsync(admin, otherUnit, reviewerId, preventSelf: true);
        var endpoint = $"{Base}/studio";
        async Task<IntakeDto> Approve(CreateIntakeCommand body)
        {
            var request = await PostAsync(admin, "studio", body with { SubmissionKey = Guid.NewGuid() });
            (await ActAsync(admin, request, 1, "Submit")).EnsureSuccessStatusCode();
            (await ActAsync(reviewer, request, 3, "Approve")).EnsureSuccessStatusCode();
            return (await admin.GetFromJsonAsync<List<IntakeDto>>($"{endpoint}?requestId={request}"))!.Single();
        }
        var code = new StudioField("Site", "الموقع", "text", null, "site");
        var schema = new CreateIntakeCommand(path, Guid.NewGuid(), "Locations", null, [code]);
        var sites = await Approve(schema);
        var source = await Approve(schema with { FormId = sites.Id, Fields = [code with { Value = "Muscat" }] });
        var reference = new StudioField("Place", "المكان", "reference", null, "place", RelatedCollection: sites.Id);
        var related = schema with { Subject = "Equipment", Fields = [reference] };
        (await admin.PostAsJsonAsync(endpoint, related with { VersionId = otherPath })).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var assets = await Approve(related);
        var linked = related with { FormId = assets.Id, Fields = [reference with { Value = source.Id.ToString() }] };
        (await requester.PostAsJsonAsync(endpoint, linked)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await admin.PostAsJsonAsync(endpoint, linked with { Fields = [reference with { Value = sites.Id.ToString() }] }))
            .StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var item = await Approve(linked);
        item.Fields.Single().Value.ShouldBe(source.Id.ToString());
        (await admin.PostAsJsonAsync(endpoint, linked with { Fields = [reference with { Value = item.Id.ToString() }] }))
            .StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
