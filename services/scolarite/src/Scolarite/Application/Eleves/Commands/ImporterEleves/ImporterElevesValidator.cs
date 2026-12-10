using BuildingBlocks.Application.Validation;
using FluentValidation;

namespace Scolarite.Application.Eleves.Commands.ImporterEleves;

/// <summary>Fichier présent et de 5 Mo au plus (taille vérifiée quand le flux la connaît) ; le contenu est lu ligne par ligne par l'import.</summary>
internal sealed class ImporterElevesValidator : AbstractValidator<ImporterElevesCommand>
{
    public ImporterElevesValidator()
    {
        RuleFor(c => c.Contenu).NotNull()
            .Must(contenu => !contenu.CanSeek || contenu.Length <= ReglesDeForme.TaillePieceMaximale)
            .WithMessage("Fichier de 5 Mo au plus.");
    }
}
