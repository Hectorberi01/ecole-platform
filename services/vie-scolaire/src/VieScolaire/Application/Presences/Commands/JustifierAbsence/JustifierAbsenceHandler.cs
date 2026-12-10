using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.Presences;

namespace VieScolaire.Application.Presences.Commands.JustifierAbsence;

internal sealed class JustifierAbsenceHandler(IAbsenceRepository absences, IStockageFichiers stockage, IUtilisateurCourant courant) : ICommandHandler<JustifierAbsenceCommand, Result>
{
    public async Task<Result> Handle(JustifierAbsenceCommand request, CancellationToken cancellationToken)
    {
        var absence = await absences.GetAsync(new AbsenceId(request.AbsenceId), cancellationToken);
        if (absence is null || (courant.ElevesAccessibles is { } enfants && !enfants.Contains(absence.Eleve)))
        {
            return Result.Failure(VieScolaireErrors.AbsenceIntrouvable);
        }

        string? piece = null;
        if (request.Piece is not null)
        {
            var nom = Path.GetFileName(request.NomPiece ?? "piece");
            piece = await stockage.EnregistrerAsync($"justificatifs/{absence.TenantId}/{absence.Id.Value}/{nom}", request.Piece, "application/octet-stream", cancellationToken);
        }

        var justificatif = Justificatif.Depuis(request.Motif, piece);
        return justificatif.IsFailure ? Result.Failure(justificatif.Error) : absence.DeposerJustificatif(justificatif.Value);
    }
}
