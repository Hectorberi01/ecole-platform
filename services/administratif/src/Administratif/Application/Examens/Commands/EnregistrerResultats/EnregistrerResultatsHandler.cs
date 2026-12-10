using Administratif.Application.Abstractions;
using Administratif.Domain.Examens;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Examens.Commands.EnregistrerResultats;

internal sealed class EnregistrerResultatsHandler(ICandidatureRepository candidatures, TimeProvider temps) : ICommandHandler<EnregistrerResultatsCommand, Result<int>>
{
    public async Task<Result<int>> Handle(EnregistrerResultatsCommand request, CancellationToken cancellationToken)
    {
        var parEleve = (await candidatures.DeLaSessionAsync(new SessionExamenId(request.SessionId), cancellationToken)).ToDictionary(c => c.Eleve);
        foreach (var resultat in request.Resultats)
        {
            var enregistrement = parEleve.TryGetValue(resultat.EleveId, out var candidature)
                ? candidature.EnregistrerResultat(resultat.Moyenne, temps)
                : Result.Failure(AdministratifErrors.CandidatureIntrouvable);
            if (enregistrement.IsFailure)
            {
                return enregistrement.Error;
            }
        }

        return request.Resultats.Count;
    }
}
