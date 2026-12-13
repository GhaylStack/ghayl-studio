using GhaylStudio.Modules.Identity.Contracts.DTOs;
using Mediator;

namespace GhaylStudio.Modules.Identity.Contracts.v1.Roles.GetRole;

public sealed record GetRoleQuery(string Id) : IQuery<RoleDto?>;