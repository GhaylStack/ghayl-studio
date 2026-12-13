using GhaylStudio.Modules.Multitenancy.Contracts.Dtos;
using Mediator;

namespace GhaylStudio.Modules.Multitenancy.Contracts.v1.TenantProvisioning;

public sealed record GetTenantProvisioningStatusQuery(string TenantId) : IQuery<TenantProvisioningStatusDto>;