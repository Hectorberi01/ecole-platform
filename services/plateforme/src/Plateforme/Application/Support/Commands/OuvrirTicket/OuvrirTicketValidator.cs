using FluentValidation;

namespace Plateforme.Application.Support.Commands.OuvrirTicket;

internal sealed class OuvrirTicketValidator : AbstractValidator<OuvrirTicketCommand>
{
    public OuvrirTicketValidator()
    {
        RuleFor(c => c.Sujet).NotEmpty().MaximumLength(150);
        RuleFor(c => c.Message).NotEmpty().MaximumLength(4000);
    }
}
