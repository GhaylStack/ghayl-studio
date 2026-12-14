using GhaylStudio.Framework.Shared.Identity.Authorization;
using GhaylStudio.Modules.Auditing.Contracts;
using GhaylStudio.Modules.Workflows.Contracts.v1;
using GhaylStudio.Modules.Workflows.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using P = GhaylStudio.Modules.Workflows.Contracts.WorkflowPermissions;

namespace GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;

public sealed record StudioRegisterFilter(Guid UnitId, Guid CollectionId, string? Search, int Page, string? FieldKey = null);

public sealed record StudioRegisterPage(IReadOnlyList<StudioField[]> Rows, long Total, int PageSize)
{
    private const int Size = 25;

    // The caller orders current, authorized rows by request ID. Keep only one result page.
    public static Task<StudioRegisterPage> ReadAsync(
        IAsyncEnumerable<(Guid Id, string Subject, string FieldsJson)> source,
        string? search, int page, CancellationToken ct) =>
        ReadAsync(source, search, page, null, ct);

    public static async Task<StudioRegisterPage> ReadAsync(
        IAsyncEnumerable<(Guid Id, string Subject, string FieldsJson)> source,
        string? search, int page, string? fieldKey, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        var term = search?.Trim() ?? string.Empty;
        var offset = ((long)page - 1) * Size;
        long total = 0;
        var rows = new List<StudioField[]>(Size);
        await foreach (var row in source.WithCancellation(ct).ConfigureAwait(false))
        {
            ct.ThrowIfCancellationRequested();
            var fields = StudioPublication.RegisterFields(row.FieldsJson);
            // Resolve a column against the public projection only. Hidden and unknown keys look identical.
            if (fieldKey != null)
            {
                if (!Array.Exists(fields, f => (f.Key ?? f.English) == fieldKey &&
                    (term.Length == 0 || MatchesValue(f)))) continue;
            }
            else if (term.Length > 0 && !Matches(row.Id.ToString()) && !Matches(row.Subject) &&
                !Array.Exists(fields, f => Matches(f.English) || Matches(f.Arabic) || MatchesValue(f)))
                continue;
            if (total >= offset && rows.Count < Size) rows.Add(fields);
            total++;
        }
        return new(rows, total, Size);

        bool Matches(string? text) => text?.Contains(term, StringComparison.OrdinalIgnoreCase) == true;
        bool MatchesValue(StudioField field) => Matches(field.Value) ||
            field.Choices?.Any(c => c.Key == field.Value && (Matches(c.English) || Matches(c.Arabic))) == true;
    }
}

public static class FindStudioRegisterEndpoint
{
    internal static RouteHandlerBuilder MapFindStudioRegisterEndpoint(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapPost("/studio/register/search", FindAsync)
            .WithName("FindStudioRegister")
            .WithMetadata(new NoAuditAttribute { BodyOnly = true }, new Microsoft.AspNetCore.Mvc.RequestSizeLimitAttribute(4096))
            .RequirePermission(P.ReadStudio);

    private static async Task<IResult> FindAsync(StudioRegisterFilter filter, WorkflowAccess access,
        WorkflowsDbContext db, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        if (filter.Page < 1 || filter.CollectionId == Guid.Empty || filter.UnitId == Guid.Empty ||
            filter.Search?.Length > 200 || filter.FieldKey is { Length: 0 or > 64 })
            return Results.BadRequest();

        var tenant = access.Tenant;
        await access.RequireAsync(filter.UnitId, P.ReadStudio, ct).ConfigureAwait(false);
        var query = from row in db.Intakes.AsNoTracking()
                    join request in db.Requests.AsNoTracking() on row.RequestId equals request.Id
                    where row.TenantId == tenant && request.TenantId == tenant &&
                        request.UnitId == filter.UnitId && row.CollectionId == filter.CollectionId &&
                        row.FormId != null && request.Status == "Approved" &&
                        !db.Intakes.Any(child => child.TenantId == tenant && child.PreviousId == row.Id &&
                            db.Requests.Any(r => r.TenantId == tenant && r.Id == child.RequestId && r.Status == "Approved"))
                    orderby request.Id descending
                    select new ValueTuple<Guid, string, string>(row.Id, request.Subject, row.FieldsJson);
        var result = await StudioRegisterPage.ReadAsync(query.AsAsyncEnumerable(), filter.Search, filter.Page, filter.FieldKey, ct)
            .ConfigureAwait(false);
        // A revoked grant must withhold both rows and totals.
        await access.RequireAsync(filter.UnitId, P.ReadStudio, ct).ConfigureAwait(false);
        return Results.Ok(result);
    }
}
