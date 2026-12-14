using GhaylStudio.Modules.Multitenancy.Contracts.Dtos;
using Mediator;

namespace GhaylStudio.Modules.Multitenancy.Contracts.v1.TenantProvisioning;

public sealed record RetryTenantProvisioningCommand(string TenantId) : ICommand<TenantProvisioningStatusDto>;