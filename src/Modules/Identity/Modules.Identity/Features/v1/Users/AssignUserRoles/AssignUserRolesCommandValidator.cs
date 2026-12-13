using FluentValidation;
using GhaylStudio.Framework.Core.Localization;
using GhaylStudio.Modules.Identity.Contracts.v1.Users.AssignUserRoles;
using Microsoft.Extensions.Localization;

namespace GhaylStudio.Modules.Identity.Features.v1.Users.AssignUserRoles;

public sealed class AssignUserRolesCommandValidator : AbstractValidator<AssignUserRolesCommand>
{
    public AssignUserRolesCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(_ => localizer["Validation.UserIdRequired"]);

        RuleFor(x => x.UserRoles)
            .NotNull().WithMessage(_ => localizer["Validation.UserRolesRequired"]);
    }
}