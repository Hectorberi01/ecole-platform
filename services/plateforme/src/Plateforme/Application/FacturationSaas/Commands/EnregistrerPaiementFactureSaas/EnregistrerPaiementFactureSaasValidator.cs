using FluentValidation;

namespace Plateforme.Application.FacturationSaas.Commands.EnregistrerPaiementFactureSaas;

internal sealed class EnregistrerPaiementFactureSaasValidator : AbstractValidator<EnregistrerPaiementFactureSaasCommand>
{
    public EnregistrerPaiementFactureSaasValidator()
    {
        RuleFor(c => c.FactureId).NotEmpty();
        RuleFor(c => c.Montant).GreaterThan(0);
    }
}
