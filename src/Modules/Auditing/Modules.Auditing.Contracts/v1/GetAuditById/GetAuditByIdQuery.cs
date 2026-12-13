using GhaylStudio.Modules.Auditing.Contracts.Dtos;
using Mediator;

namespace GhaylStudio.Modules.Auditing.Contracts.v1.GetAuditById;

public sealed record GetAuditByIdQuery(Guid Id) : IQuery<AuditDetailDto>;