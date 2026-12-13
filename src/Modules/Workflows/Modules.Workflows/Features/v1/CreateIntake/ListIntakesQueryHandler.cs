using System.Text.Json;
using GhaylStudio.Modules.Workflows.Contracts.v1;
using GhaylStudio.Modules.Workflows.Data;
using Mediator;
using Microsoft.EntityFrameworkCore;
using P = GhaylStudio.Modules.Workflows.Contracts.WorkflowPermissions;

namespace GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;

public sealed class ListIntakesQueryHandler(WorkflowsDbContext db, WorkflowAccess access)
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
        else
            rows = rows.Where(x => x.Request.RequesterId == access.Actor);

        var result = new List<IntakeDto>();
        foreach (var row in await rows.OrderByDescending(x => x.Request.Id).Take(100)
            .ToListAsync(cancellationToken).ConfigureAwait(false))
        {
            if (query.Published && !query.RequestId.HasValue)
            {
                if (!await access.HasAsync(access.Actor, row.Request.UnitId, P.Request, cancellationToken).ConfigureAwait(false)) continue;
            }
            else if (!await access.CanReadAsync(row.Request, cancellationToken).ConfigureAwait(false)) continue;
            var summary = WorkflowProjection.Request(row.Request);
            // Publication shares labels and routing context, never the builder's identity.
            if (query.Published && !query.RequestId.HasValue)
                summary = summary with { RequesterId = Guid.Empty };
            result.Add(new IntakeDto(row.Record.Id, summary,
                row.Record.FormId, JsonSerializer.Deserialize<StudioField[]>(row.Record.FieldsJson)!));
        }
        if (query.RequestId.HasValue && result.Count == 0) throw WorkflowWriter.Missing();
        return result;
    }
}
