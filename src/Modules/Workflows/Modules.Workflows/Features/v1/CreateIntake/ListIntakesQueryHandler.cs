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
            if (units.Count == 0) return [];
            var ids = units.ToArray();
            rows = rows.Where(x => ids.Contains(x.Request.UnitId));
            if (query.Before is Guid cursor) rows = rows.Where(x => x.Request.Id.CompareTo(cursor) < 0);
        }
        var result = new List<IntakeDto>();
        var scopes = new Dictionary<Guid, bool>();
        foreach (var row in await rows.OrderByDescending(x => x.Request.Id).Take(100)
            .ToListAsync(cancellationToken).ConfigureAwait(false))
        {
            if ((query.Published || query.Register) && !query.RequestId.HasValue)
            {
                var unit = row.Request.UnitId;
                if (!scopes.TryGetValue(unit, out bool allowed))
                {
                    allowed = await access.HasAsync(access.Actor, unit, P.ReadStudio, cancellationToken).ConfigureAwait(false) ||
                        (query.Published && await access.HasAsync(access.Actor, unit, P.Request, cancellationToken).ConfigureAwait(false));
                    scopes.Add(unit, allowed);
                }
                if (!allowed) continue;
            }
            else if (query.RequestId.HasValue && !await access.CanReadAsync(row.Request, cancellationToken).ConfigureAwait(false)) continue;
            var summary = WorkflowProjection.Request(row.Request);
            // Publication shares labels and routing context, never the builder's identity.
            if ((query.Published || query.Register) && !query.RequestId.HasValue)
                summary = summary with { RequesterId = Guid.Empty };
            result.Add(new IntakeDto(row.Record.Id, summary,
                row.Record.FormId, StudioPublication.Fields(row.Record), row.Record.PreviousId, row.Record.CollectionId, row.Record.Edition));
        }
        if (query.RequestId.HasValue && result.Count == 0) throw WorkflowWriter.Missing();
        return result;
    }
}
