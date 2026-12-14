using FluentValidation;
using GhaylStudio.Modules.Auditing.Contracts.v1.GetSecurityAudits;
using GhaylStudio.Modules.Auditing.Localization;
using Microsoft.Extensions.Localization;

namespace GhaylStudio.Modules.Auditing.Features.v1.GetSecurityAudits;

public sealed class GetSecurityAuditsQueryValidator : AbstractValidator<GetSecurityAuditsQuery>
{
    public GetSecurityAuditsQueryValidator(IStringLocalizer<AuditingResources> localizer)
    {
        RuleFor(q => q)
            .Must(q => !q.FromUtc.HasValue || !q.ToUtc.HasValue || q.FromUtc <= q.ToUtc)
            .WithMessage(_ => localizer["Validation.DateRangeOrder"]);
    }
}
