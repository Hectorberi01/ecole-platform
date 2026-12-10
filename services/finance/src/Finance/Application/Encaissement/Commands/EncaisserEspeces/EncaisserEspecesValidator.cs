using FluentValidation;

namespace Finance.Application.Encaissement.Commands.EncaisserEspeces;

internal sealed class EncaisserEspecesValidator : AbstractValidator<EncaisserEspecesCommand>
{
    public EncaisserEspecesValidator()
    {
        RuleFor(c => c.IdentifiantClient).NotEmpty();
        RuleFor(c => c.EcheancierId).NotEmpty();
        RuleFor(c => c.Montant).GreaterThan(0);
    }
}
