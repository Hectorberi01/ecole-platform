using FluentValidation;

namespace Communication.Application.Messagerie.Commands.EnvoyerMessage;

internal sealed class EnvoyerMessageValidator : AbstractValidator<EnvoyerMessageCommand>
{
    public EnvoyerMessageValidator()
    {
        RuleFor(c => c.Texte).NotEmpty().MaximumLength(4000);
        RuleFor(c => c.Sujet).NotEmpty().MaximumLength(150).When(c => c.ConversationId is null);
        RuleFor(c => c.Destinataires).NotEmpty().When(c => c.ConversationId is null);
    }
}
