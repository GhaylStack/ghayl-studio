using GhaylStudio.Framework.Core.Domain;
using GhaylStudio.Modules.Chat.Contracts.v1.DTOs;

namespace GhaylStudio.Modules.Chat.Domain.Events;

public sealed record ChannelCreatedDomainEvent(
    Guid ChannelId,
    ChannelType Type,
    string? Name,
    string CreatedByUserId,
    Guid EventId,
    DateTimeOffset OccurredOnUtc) : DomainEvent(EventId, OccurredOnUtc);
