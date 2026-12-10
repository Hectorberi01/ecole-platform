using FluentValidation;

namespace Identite.Application.Sessions.Commands.RafraichirSession;

internal sealed class RafraichirSessionValidator : AbstractValidator<RafraichirSessionCommand>
{
    public RafraichirSessionValidator()
    {
        RuleFor(c => c.SessionId).NotEmpty();
        RuleFor(c => c.JetonRafraichissement).NotEmpty().MaximumLength(200);
    }
}
