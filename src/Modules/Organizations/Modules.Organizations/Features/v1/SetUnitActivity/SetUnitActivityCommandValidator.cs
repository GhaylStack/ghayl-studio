using FluentValidation;
using GhaylStudio.Modules.Organizations.Contracts.v1;
using GhaylStudio.Modules.Organizations.Localization;
using Microsoft.Extensions.Localization;

namespace GhaylStudio.Modules.Organizations.Features.v1.SetUnitActivity;

public sealed class SetUnitActivityCommandValidator : AbstractValidator<SetUnitActivityCommand>
{
    public SetUnitActivityCommandValidator(IStringLocalizer<OrganizationsResources> localizer)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        RuleFor(x => x.Id).NotEmpty().WithName(localizer["Organizations.Field.Id"]);
    }
}
