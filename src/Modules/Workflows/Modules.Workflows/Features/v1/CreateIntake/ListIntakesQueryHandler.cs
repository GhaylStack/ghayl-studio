using GhaylStudio.Modules.Identity.Contracts.Services;
using GhaylStudio.Modules.Organizations.Contracts;
using GhaylStudio.Modules.Workflows.Contracts.v1;
using GhaylStudio.Modules.Workflows.Data;
using Mediator;
using Microsoft.EntityFrameworkCore;
using P = GhaylStudio.Modules.Workflows.Contracts.WorkflowPermissions;

namespace GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;

public sealed class ListIntakesQueryHandler(WorkflowsDbContext db, WorkflowAccess access,
    IOrganizationParticipants organizations, IUserPermissionService permissions)
    : IQueryHandler<ListIntakesQuery, IReadOnlyList<IntakeDto>>
{
    public async ValueTask<IReadOnlyList<IntakeDto>> Handle(ListIntakesQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        string tenant = access.Tenant;
        var rows = from record in db.Intakes.AsNoTracking()
                   join request in db.Requests.AsNoTracking() on record.RequestId equals request.Id
                   where record.TenantId == tenant && request.TenantId == tenant
                   select new { Record = record, Request = request };
        if (query.RequestId is Guid id)
            rows = rows.Where(x => x.Request.Id == id);
        else if (query.Published)
            rows = rows.Where(x => x.Record.FormId == null && x.Request.Status == "Approved");
        else if (query.Register)
            rows = rows.Where(x => x.Record.FormId != null && x.Request.Status == "Approved" &&
                !db.Intakes.Any(child => child.TenantId == tenant && child.PreviousId == x.Record.Id &&
                    db.Requests.Any(r => r.TenantId == tenant && r.Id == child.RequestId && r.Status == "Approved")));
        else
            rows = rows.Where(x => x.Request.RequesterId == access.Actor);

        if (!query.RequestId.HasValue)
        {
            var units = await VisibleUnitsAsync().ConfigureAwait(false);
            if (units.Count == 0) return [];
            var ids = units.ToArray();
            rows = rows.Where(x => ids.Contains(x.Request.UnitId));
            if (query.Before is Guid cursor) rows = rows.Where(x => x.Request.Id.CompareTo(cursor) < 0);
        }
        var page = rows.OrderByDescending(x => x.Request.Id).Take(100);
        if (!query.RequestId.HasValue && (query.Published || query.Register))
        {
            // Do not materialize submission keys, audit metadata or requester identities for shared pages.
            var shared = await page.Select(x => new
            {
                x.Record.Id, x.Record.FormId, x.Record.PreviousId, x.Record.CollectionId, x.Record.Edition,
                x.Record.FieldsJson, x.Request.UnitId,
                Summary = new WorkflowRequestDto(x.Request.Id, x.Request.VersionId, x.Request.UnitId, Guid.Empty,
                    x.Request.Subject, x.Request.SourceType, x.Request.SourceId, x.Request.Status,
                    x.Request.Step, x.Request.Revision)
            }).ToListAsync(cancellationToken).ConfigureAwait(false);
            if (shared.Count == 0) return [];

            // Recheck live grants after the read, including revocations, with one query per permission
            // rather than repeating the profile, unit and scope queries for each distinct unit.
            var current = await VisibleUnitsAsync().ConfigureAwait(false);
            return shared.Where(x => current.Contains(x.UnitId))
                .Select(x => new IntakeDto(x.Id, x.Summary, x.FormId,
                    x.FormId.HasValue ? StudioPublication.RegisterFields(x.FieldsJson) : StudioPublication.Fields(x.FieldsJson),
                    x.PreviousId, x.CollectionId, x.Edition, null)).ToList();
        }
        var result = new List<IntakeDto>();
        foreach (var row in await page.ToListAsync(cancellationToken).ConfigureAwait(false))
        {
            if (query.RequestId.HasValue && !await access.CanReadAsync(row.Request, cancellationToken).ConfigureAwait(false)) continue;
            if (query.Baseline && query.RequestId.HasValue)
            {
                if (row.Record.FormId.HasValue || !row.Record.PreviousId.HasValue) throw WorkflowWriter.Missing();
                var prior = await (from i in db.Intakes.AsNoTracking()
                                   join r in db.Requests.AsNoTracking() on i.RequestId equals r.Id
                                   where i.TenantId == tenant && r.TenantId == tenant && i.Id == row.Record.PreviousId &&
                                       i.FormId == null && r.UnitId == row.Request.UnitId && r.Status == "Approved"
                                   select new { Item = i, Request = r }).SingleOrDefaultAsync(cancellationToken)
                                   .ConfigureAwait(false) ?? throw WorkflowWriter.Missing();
                return [new IntakeDto(prior.Item.Id, WorkflowProjection.Request(prior.Request) with { RequesterId = Guid.Empty },
                    null, StudioPublication.Fields(prior.Item), prior.Item.PreviousId, prior.Item.CollectionId, prior.Item.Edition, null)];
            }
            var summary = WorkflowProjection.Request(row.Request);
            result.Add(new IntakeDto(row.Record.Id, summary,
                row.Record.FormId, StudioPublication.Fields(row.Record), row.Record.PreviousId, row.Record.CollectionId, row.Record.Edition,
                row.Request.RequesterId == access.Actor && row.Request.Status == "Draft" ? row.Record.SubmissionKey : null));
        }
        if (query.RequestId.HasValue && result.Count == 0) throw WorkflowWriter.Missing();
        return result;

        async Task<HashSet<Guid>> VisibleUnitsAsync()
        {
            if (!await access.ActiveUserAsync(access.Actor, cancellationToken).ConfigureAwait(false)) return [];
            var units = new HashSet<Guid>();
            foreach (string permission in new[] { P.Request, P.ReadStudio })
            {
                if (!query.Published && permission != (query.Register ? P.ReadStudio : P.Request)) continue;
                if (!await permissions.HasPermissionAsync(access.Actor.ToString(), permission, cancellationToken).ConfigureAwait(false))
                    continue;
                var granted = await organizations.ListActiveUnitsAsync(permission, cancellationToken).ConfigureAwait(false);
                units.UnionWith(granted.Select(u => u.Id));
            }
            return units;
        }
    }
}
