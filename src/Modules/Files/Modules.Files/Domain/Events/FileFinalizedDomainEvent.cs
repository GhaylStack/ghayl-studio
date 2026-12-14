using GhaylStudio.Framework.Core.Domain;
using GhaylStudio.Modules.Files.Contracts.v1.DTOs;

namespace GhaylStudio.Modules.Files.Domain.Events;

public sealed record FileFinalizedDomainEvent(
    Guid FileAssetId,
    string OwnerType,
    Guid? OwnerId,
    FileAssetStatus FinalStatus,
    Guid EventId,
    DateTimeOffset OccurredOnUtc) : DomainEvent(EventId, OccurredOnUtc);
