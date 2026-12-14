using GhaylStudio.Modules.Identity.Contracts.DTOs;
using Mediator;

namespace GhaylStudio.Modules.Identity.Contracts.v1.Roles.GetRoleWithPermissions;

public sealed record GetRoleWithPermissionsQuery(string Id) : IQuery<RoleDto>;