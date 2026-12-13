using Finbuckle.MultiTenant.Abstractions;
using GhaylStudio.Framework.Shared.Multitenancy;
using GhaylStudio.Modules.Multitenancy.Contracts.Authorization;
using GhaylStudio.Modules.Multitenancy.Contracts;
using GhaylStudio.Modules.Multitenancy.Contracts.v1.ResetTenantTheme;
using Mediator;

namespace GhaylStudio.Modules.Multitenancy.Features.v1.ResetTenantTheme;

public sealed class ResetTenantThemeCommandHandler(
    ITenantThemeService themeService,
    IMultiTenantContextAccessor<AppTenantInfo> tenantAccessor)
    : ICommandHandler<ResetTenantThemeCommand>
{
    public async ValueTask<Unit> Handle(ResetTenantThemeCommand command, CancellationToken cancellationToken)
    {
        var tenantId = tenantAccessor.MultiTenantContext?.TenantInfo?.Id
            ?? throw new InvalidOperationException("No tenant context available");

        await themeService.ResetThemeAsync(tenantId, cancellationToken);

        return Unit.Value;
    }
}