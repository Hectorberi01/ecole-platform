using BuildingBlocks.Application.Validation;
using FluentValidation;

namespace VieScolaire.Application.Presences.Commands.JustifierAbsence;

internal sealed class JustifierAbsenceValidator : AbstractValidator<JustifierAbsenceCommand>
{
    public JustifierAbsenceValidator()
    {
        RuleFor(c => c.Piece).Must((c, piece) => ReglesDeForme.PieceAcceptable(piece, c.NomPiece))
            .WithMessage("Pièce jointe : PDF, JPG ou PNG de 5 Mo au plus.");
    }
}
