using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;

namespace Scolarite.Application.Mobilite.Queries.TransfertsEcole;

internal sealed class TransfertsEcoleHandler(IDemandeTransfertRepository demandes, IEleveRepository eleves, IUtilisateurCourant courant)
    : IQueryHandler<TransfertsEcoleQuery, Result<IReadOnlyList<TransfertEcoleDto>>>
{
    public async Task<Result<IReadOnlyList<TransfertEcoleDto>>> Handle(TransfertsEcoleQuery request, CancellationToken cancellationToken)
    {
        var ecole = courant.RequireEcoleId();
        var liste = new List<TransfertEcoleDto>();
        foreach (var d in await demandes.DeLEcoleAsync(cancellationToken))
        {
            var arrivee = d.EcoleAccueil.Value == ecole;
            var nom = d.EtatCivilTransmis is { } transmis ? $"{transmis.Prenoms} {transmis.Nom}" : null;
            if (!arrivee && await eleves.GetAsync(d.EleveOrigine, cancellationToken) is { } eleve)
            {
                nom = $"{eleve.EtatCivil.Prenoms} {eleve.EtatCivil.Nom}";
            }

            liste.Add(new TransfertEcoleDto(
                d.Id.Value,
                arrivee,
                d.EleveOrigine.Value,
                nom,
                d.EcoleOrigine.Value,
                d.EcoleAccueil.Value,
                d.Statut.ToString(),
                d.DemandeeLe,
                d.MemeGroupe,
                d.ClasseAccueil?.Value,
                d.EleveAccueil?.Value,
                d.MotifReport?.ToString(),
                d.MotifAnnulation));
        }

        return liste;
    }
}
