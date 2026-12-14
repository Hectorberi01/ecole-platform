using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Bulletins;
using Evaluation.Domain.Programme;

namespace Evaluation.Application.Bulletins.Commands.ApprecierBulletin;

internal sealed class ApprecierBulletinHandler(IBulletinRepository bulletins) : ICommandHandler<ApprecierBulletinCommand, Result>
{
    public async Task<Result> Handle(ApprecierBulletinCommand request, CancellationToken cancellationToken)
    {
        var bulletin = await bulletins.DeLEleveAsync(request.EleveId, request.PeriodeId, cancellationToken);
        if (bulletin is null)
        {
            return Result.Failure(EvaluationErrors.BulletinIntrouvable);
        }

        foreach (var saisie in request.Matieres.Where(m => !string.IsNullOrWhiteSpace(m.Texte)))
        {
            var matiere = CodeMatiere.Depuis(saisie.Matiere);
            var appreciation = Appreciation.Depuis(saisie.Texte);
            if (matiere.IsFailure || appreciation.IsFailure)
            {
                return Result.Failure(matiere.IsFailure ? matiere.Error : appreciation.Error);
            }

            var resultat = bulletin.Apprecier(matiere.Value, appreciation.Value);
            if (resultat.IsFailure)
            {
                return resultat;
            }
        }

        if (string.IsNullOrWhiteSpace(request.Generale))
        {
            return Result.Success();
        }

        var generale = Appreciation.Depuis(request.Generale);
        return generale.IsFailure ? Result.Failure(generale.Error) : bulletin.ApprecierGlobalement(generale.Value);
    }
}
