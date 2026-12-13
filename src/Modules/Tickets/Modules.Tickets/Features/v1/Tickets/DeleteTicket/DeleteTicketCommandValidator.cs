using FluentValidation;
using GhaylStudio.Modules.Tickets.Contracts.v1.Tickets;

namespace GhaylStudio.Modules.Tickets.Features.v1.Tickets.DeleteTicket;

public sealed class DeleteTicketCommandValidator : AbstractValidator<DeleteTicketCommand>
{
    public DeleteTicketCommandValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
    }
}
