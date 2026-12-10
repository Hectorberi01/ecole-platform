using BuildingBlocks.Application.Validation;
using FluentValidation;

namespace Evaluation.Application.Notes.Commands.SaisirNotes;

internal sealed class SaisirNotesValidator : AbstractValidator<SaisirNotesCommand>
{
    public SaisirNotesValidator()
    {
        RuleFor(c => c.Notes).ListeSaisie(300).SansDoublon(n => n.EleveId);
    }
}
