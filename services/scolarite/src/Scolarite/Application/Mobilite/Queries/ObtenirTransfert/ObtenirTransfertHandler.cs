using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Eleves;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Application.Mobilite.Queries.ObtenirTransfert;

internal sealed class ObtenirTransfertHandler(IDemandeTransfertRepository demandes, IEleveRepository eleves, AccesParent acces, IUtilisateurCourant courant)
    : IQueryHandler<ObtenirTransfertQuery, Result<TransfertDto>>
{
    public async Task<Result<TransfertDto>> Handle(ObtenirTransfertQuery request, CancellationToken cancellationToken)
    {
        var demande = await demandes.GetAsync(new DemandeTransfertId(request.DemandeTransfertId), cancellationToken);
        var ecole = courant.RequireEcoleId();
        if (demande is null || (demande.EcoleOrigine.Value != ecole && demande.EcoleAccueil.Value != ecole))
        {
            return ScolariteErrors.TransfertIntrouvable;
        }

        if (acces.AgitEnParent)
        {
            var eleve = await eleves.GetAsync(demande.EleveOrigine, cancellationToken);
            if (eleve is null || !await acces.EstTuteurDeAsync(eleve, cancellationToken))
            {
                return ScolariteErrors.TransfertIntrouvable;
            }
        }

        return new TransfertDto(
            demande.Id.Value,
            demande.EleveOrigine.Value,
            demande.EcoleOrigine.Value,
            demande.EcoleAccueil.Value,
            demande.Statut.ToString(),
            demande.DemandeeLe,
            demande.ClasseAccueil?.Value,
            demande.MotifReport?.ToString(),
            demande.MotifAnnulation);
    }
}
