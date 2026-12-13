using FluentValidation;
using GhaylStudio.Modules.Organizations.Contracts.v1;
using GhaylStudio.Modules.Organizations.Localization;
using Microsoft.Extensions.Localization;

namespace GhaylStudio.Modules.Organizations.Features.v1.MoveUnit;

public sealed class MoveUnitCommandValidator : AbstractValidator<MoveUnitCommand>
{
    public MoveUnitCommandValidator(IStringLocalizer<OrganizationsResources> localizer)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        RuleFor(x => x.Id).NotEmpty().WithName(localizer["Organizations.Field.Id"]);
    }
}
