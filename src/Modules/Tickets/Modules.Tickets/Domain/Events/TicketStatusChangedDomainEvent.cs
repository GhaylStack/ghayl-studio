using GhaylStudio.Framework.Core.Domain;
using GhaylStudio.Modules.Tickets.Contracts.Dtos;

namespace GhaylStudio.Modules.Tickets.Domain.Events;

public sealed record TicketStatusChangedDomainEvent(
    Guid TicketId,
    TicketStatus PreviousStatus,
    TicketStatus NewStatus,
    Guid EventId,
    DateTimeOffset OccurredOnUtc) : DomainEvent(EventId, OccurredOnUtc);
