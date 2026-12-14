using GhaylStudio.Modules.Multitenancy.Contracts.Dtos;
using Mediator;

namespace GhaylStudio.Modules.Multitenancy.Contracts.v1.GetTenantStatus;

public sealed record GetTenantStatusQuery(string TenantId) : IQuery<TenantStatusDto>;