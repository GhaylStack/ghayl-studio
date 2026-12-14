using GhaylStudio.Modules.Multitenancy.Contracts.Dtos;
using Mediator;

namespace GhaylStudio.Modules.Multitenancy.Contracts.v1.UpdateTenantTheme;

public sealed record UpdateTenantThemeCommand(TenantThemeDto Theme) : ICommand;