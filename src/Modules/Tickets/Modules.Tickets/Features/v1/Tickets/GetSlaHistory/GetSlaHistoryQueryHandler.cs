using GhaylStudio.Modules.Tickets.Contracts.v1.Tickets;
using GhaylStudio.Modules.Tickets.Data;
using GhaylStudio.Modules.Tickets.Sla;
using Microsoft.EntityFrameworkCore;
using Mediator;
using GhaylStudio.Framework.Core.Exceptions;
using GhaylStudio.Modules.Tickets.Localization;
using GhaylStudio.Modules.Tickets.Contracts.Dtos;

namespace GhaylStudio.Modules.Tickets.Features.v1.Tickets.GetSlaHistory;

public sealed class GetSlaHistoryQueryHandler(TicketServiceLevels sla, TicketsDbContext db) : IQueryHandler<GetSlaHistoryQuery, IReadOnlyList<SlaHistoryDto>>
{
    public async ValueTask<IReadOnlyList<SlaHistoryDto>> Handle(GetSlaHistoryQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        var visible = await sla.VisibleAsync(cancellationToken).ConfigureAwait(false);
        if (!await visible.AnyAsync(t => t.Id == query.TicketId, cancellationToken).ConfigureAwait(false))
            throw new NotFoundException("Ticket unavailable.").Localized<TicketsResources>("Tickets.TicketNotFound", query.TicketId);
        return await db.SlaHistory.AsNoTracking().Where(h => h.TicketId == query.TicketId).OrderBy(h => h.AtUtc).ThenBy(h => h.Id)
            .Select(h => new SlaHistoryDto(h.Action, h.Target, h.AtUtc, h.ActorId, h.RecipientId)).ToListAsync(cancellationToken).ConfigureAwait(false);
    }
}
