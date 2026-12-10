using FluentValidation;

namespace Plateforme.Application.FacturationSaas.Commands.RapprocherEffectif;

/// <summary>Instantané de Scolarité : les listes peuvent être vides (école sans élève), jamais absentes.</summary>
internal sealed class RapprocherEffectifValidator : AbstractValidator<RapprocherEffectifCommand>
{
    public RapprocherEffectifValidator()
    {
        RuleFor(c => c.Facturables).NotNull();
        RuleFor(c => c.Transferes).NotNull();
    }
}
