using GhaylStudio.Modules.Identity.Contracts.DTOs;
using Mediator;

namespace GhaylStudio.Modules.Identity.Contracts.v1.Groups.GetGroupById;

public sealed record GetGroupByIdQuery(Guid Id) : IQuery<GroupDto>;