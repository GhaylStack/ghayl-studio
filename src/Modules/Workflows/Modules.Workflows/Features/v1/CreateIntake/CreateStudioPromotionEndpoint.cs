using System.Security.Cryptography;
using System.Text.Json;
using GhaylStudio.Framework.Shared.Identity.Authorization;
using GhaylStudio.Modules.Workflows.Contracts.v1;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using P = GhaylStudio.Modules.Workflows.Contracts.WorkflowPermissions;

namespace GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;

public static class CreateStudioPromotionEndpoint
{
    internal static RouteGroupBuilder MapStudioExchange(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/studio").RequirePermission(P.ManageDefinitions);
        group.AddEndpointFilter(PreventCaching);
        group.MapGet("/export", StudioExchange.ExportAsync).WithName("ExportStudioBundle");
        group.MapPost("/import", StudioExchange.ImportAsync).WithName("CreateStudioPromotion")
            .WithMetadata(new Microsoft.AspNetCore.Mvc.RequestSizeLimitAttribute(180000));
        group.MapGet("/sources", StudioExchange.SourcesAsync).WithName("ListStudioSources");
        group.MapPost("/lookup", StudioExchange.LookupAsync).WithName("GetStudioOptions");
        return group;
    }

    private static ValueTask<object?> PreventCaching(EndpointFilterInvocationContext invocation, EndpointFilterDelegate next)
    {
        invocation.HttpContext.Response.Headers.CacheControl = "no-store";
        return next(invocation);
    }
}

internal static class StudioExchange
{
    private static async Task<IConfigurationSection> ScopeAsync(Guid unit, WorkflowWriter writer,
        IConfiguration config, CancellationToken ct)
    {
        await writer.Access.RequireAsync(unit, P.ManageDefinitions, ct).ConfigureAwait(false);
        await writer.Access.RequireAsync(unit, P.Request, ct).ConfigureAwait(false);
        var settings = config.GetSection($"Studio:Units:{unit:D}");
        if (settings["Tenant"] != writer.Access.Tenant || !StudioBundles.Identifier(settings["Environment"]))
            throw WorkflowWriter.Missing();
        return settings;
    }

    private static async Task<IConfigurationSection> TargetAsync(Guid versionId, WorkflowWriter writer,
        IConfiguration config, CancellationToken ct)
    {
        var tenant = writer.Access.Tenant;
        var unit = await writer.Db.Definitions.Where(d => d.TenantId == tenant && d.Id == versionId &&
            d.Active && d.PreventSelfApproval).Select(d => (Guid?)d.UnitId).SingleOrDefaultAsync(ct)
            .ConfigureAwait(false) ?? throw WorkflowWriter.Missing();
        return await ScopeAsync(unit, writer, config, ct).ConfigureAwait(false);
    }

    internal static async Task<StudioBundle> ExportAsync(Guid formId, WorkflowWriter writer, IConfiguration config,
        CancellationToken ct)
    {
        var tenant = writer.Access.Tenant;
        var row = await (from f in writer.Db.Intakes.AsNoTracking()
                         join r in writer.Db.Requests.AsNoTracking() on f.RequestId equals r.Id
                         where r.TenantId == tenant && f.TenantId == tenant && r.Status == "Approved" &&
                               f.FormId == null && f.Id == formId
                         select new { Form = f, r.UnitId, r.Subject }).SingleOrDefaultAsync(ct).ConfigureAwait(false)
            ?? throw WorkflowWriter.Missing();
        var settings = await ScopeAsync(row.UnitId, writer, config, ct).ConfigureAwait(false);
        var release = new StudioRelease(1, settings["Environment"]!, tenant, row.UnitId, formId, row.Form.CollectionId,
            row.Form.Edition, row.Subject, StudioPublication.Fields(row.Form));
        try
        {
            return StudioBundles.Sign(release, settings["SigningKey"] ?? throw WorkflowWriter.Missing());
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException or ArgumentException)
        {
            throw WorkflowWriter.Conflict();
        }
    }

    internal static async Task<Guid> ImportAsync(StudioPromotion input, WorkflowWriter writer, IConfiguration config,
        CancellationToken ct)
    {
        var settings = await TargetAsync(input.VersionId, writer, config, ct).ConfigureAwait(false);
        if (input.Bundle == null || settings["TrustedOrigin"] is not string origin || origin == settings["Environment"] ||
            !Guid.TryParse(settings["TrustedUnit"], out var sourceUnit) || settings["VerifyKey"] is not string key)
            throw WorkflowWriter.Conflict();
        StudioRelease release;
        try { release = StudioBundles.Verify(input.Bundle, key, origin, writer.Access.Tenant, sourceUnit); }
        catch (Exception ex) when (ex is CryptographicException or JsonException or FormatException or ArgumentException)
        {
            throw WorkflowWriter.Conflict();
        }

        var digest = SHA256.HashData(Convert.FromBase64String(input.Bundle.Payload));
        var command = new CreateIntakeCommand(input.VersionId, new Guid(digest.AsSpan(0, 16)), release.Subject, null, release.Fields);
        var trace = $"Studio v1 {origin}/{sourceUnit:D}/{release.FormId:D} edition {release.Edition} SHA256 {Convert.ToHexString(digest)}";
        return await new CreateIntakeCommandHandler(writer).CreateAsync(command, trace, ct).ConfigureAwait(false);
    }

    internal static async Task<StudioSource[]> SourcesAsync(Guid versionId, WorkflowWriter writer, IConfiguration config,
        CancellationToken ct)
    {
        var settings = await TargetAsync(versionId, writer, config, ct).ConfigureAwait(false);
        return settings.GetSection("Sources").GetChildren()
            .Where(s => StudioBundles.Identifier(s.Key) && s["Kind"] is "Postgres" or "Https")
            .Select(s => new StudioSource(s.Key, s["Kind"]!)).ToArray();
    }

    internal static async Task<IReadOnlyList<StudioChoice>> LookupAsync(StudioLookup input, WorkflowWriter writer, IConfiguration config,
        CancellationToken ct)
    {
        if (!StudioBundles.Identifier(input.Source)) throw WorkflowWriter.Missing();
        var settings = await TargetAsync(input.VersionId, writer, config, ct).ConfigureAwait(false);
        var source = settings.GetSection($"Sources:{input.Source}");
        if (source["Kind"] is not ("Postgres" or "Https")) throw WorkflowWriter.Missing();
        var options = await StudioConnectors.ReadAsync(config, source, writer.Access.Tenant, Guid.Parse(settings.Key), ct)
            .ConfigureAwait(false);
        await TargetAsync(input.VersionId, writer, config, ct).ConfigureAwait(false);
        return options;
    }
}
