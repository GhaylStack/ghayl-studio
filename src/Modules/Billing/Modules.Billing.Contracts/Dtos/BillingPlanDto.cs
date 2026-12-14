using GhaylStudio.Framework.Shared.Quota;

namespace GhaylStudio.Modules.Billing.Contracts.Dtos;

public sealed record BillingPlanDto(
    Guid Id,
    string Key,
    string Name,
    string Currency,
    decimal MonthlyBasePrice,
    IReadOnlyDictionary<QuotaResource, decimal> OverageRates,
    bool IsActive,
    PlanInterval Interval,
    decimal? AnnualPrice);
