using BuildingBlocks.Application.Validation;
using FluentValidation;

namespace VieScolaire.Application.Discipline.Commands.SignalerIncident;

internal sealed class SignalerIncidentValidator : AbstractValidator<SignalerIncidentCommand>
{
    public SignalerIncidentValidator()
    {
        RuleFor(c => c.Eleves).ListeSaisie(50).SansDoublon(e => e);
    }
}
