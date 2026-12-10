using FluentValidation;

namespace Plateforme.Application.FacturationSaas.Commands.EmettreFacturesSaas;

internal sealed class EmettreFacturesSaasValidator : AbstractValidator<EmettreFacturesSaasCommand>
{
    public EmettreFacturesSaasValidator() => RuleFor(c => c.DelaiPaiementJours).InclusiveBetween(1, 90);
}
