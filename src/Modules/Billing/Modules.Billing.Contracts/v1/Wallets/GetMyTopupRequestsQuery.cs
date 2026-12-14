using GhaylStudio.Framework.Shared.Persistence;
using GhaylStudio.Modules.Billing.Contracts.Dtos;
using Mediator;

namespace GhaylStudio.Modules.Billing.Contracts.v1.Wallets;

public sealed record GetMyTopupRequestsQuery(
    TopupRequestStatus? Status = null,
    int PageNumber = 1,
    int PageSize = 20) : IQuery<PagedResponse<TopupRequestDto>>;
