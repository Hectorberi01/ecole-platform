using FluentValidation;

namespace Plateforme.Application.Support.Commands.AccorderAccesAssistance;

internal sealed class AccorderAccesAssistanceValidator : AbstractValidator<AccorderAccesAssistanceCommand>
{
    public AccorderAccesAssistanceValidator()
    {
        RuleFor(c => c.EcoleId).NotEmpty();
        RuleFor(c => c.AgentId).NotEmpty();
        RuleFor(c => c.TicketId).NotEmpty();
        RuleFor(c => c.Motif).NotEmpty().MaximumLength(500);
    }
}
