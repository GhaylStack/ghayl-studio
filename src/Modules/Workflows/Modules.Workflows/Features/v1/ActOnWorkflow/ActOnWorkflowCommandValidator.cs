using FluentValidation;
using GhaylStudio.Modules.Workflows.Contracts.v1;

namespace GhaylStudio.Modules.Workflows.Features.v1.ActOnWorkflow;

public sealed class ActOnWorkflowCommandValidator : AbstractValidator<ActOnWorkflowCommand>
{
    public ActOnWorkflowCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ExpectedRevision).GreaterThan(0);
        RuleFor(x => x.Action).Must(a => a is "Submit" or "Cancel" or "Approve" or "Reject" or "Return");
        RuleFor(x => x.Comment).MaximumLength(2000).Must(value => value?.Contains('\0', StringComparison.Ordinal) != true);
    }
}
