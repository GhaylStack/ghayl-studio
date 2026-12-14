using FluentValidation;
using GhaylStudio.Framework.Core.Localization;
using GhaylStudio.Framework.Web.Validation;
using GhaylStudio.Modules.Multitenancy.Contracts.v1.GetTenants;
using Microsoft.Extensions.Localization;

namespace GhaylStudio.Modules.Multitenancy.Features.v1.GetTenants;

public sealed class GetTenantsQueryValidator : AbstractValidator<GetTenantsQuery>
{
    public GetTenantsQueryValidator(IStringLocalizer<SharedResources> localizer)
    {
        Include(new PagedQueryValidator<GetTenantsQuery>(localizer));
    }
}