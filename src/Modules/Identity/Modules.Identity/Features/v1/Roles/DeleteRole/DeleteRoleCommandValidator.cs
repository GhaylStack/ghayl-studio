using FluentValidation;
using GhaylStudio.Framework.Core.Localization;
using GhaylStudio.Modules.Identity.Contracts.v1.Roles.DeleteRole;
using Microsoft.Extensions.Localization;

namespace GhaylStudio.Modules.Identity.Features.v1.Roles.DeleteRole;

public sealed class DeleteRoleCommandValidator : AbstractValidator<DeleteRoleCommand>
{
    public DeleteRoleCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(_ => localizer["Validation.RoleIdRequired"]);
    }
}