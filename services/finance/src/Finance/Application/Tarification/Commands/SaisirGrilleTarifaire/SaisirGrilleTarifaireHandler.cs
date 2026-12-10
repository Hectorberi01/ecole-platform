using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Finance.Application.Abstractions;
using Finance.Application.Echanges;
using Finance.Domain.Tarification;

namespace Finance.Application.Tarification.Commands.SaisirGrilleTarifaire;

internal sealed class SaisirGrilleTarifaireHandler(IGrilleTarifaireRepository grilles, IUtilisateurCourant courant) : ICommandHandler<SaisirGrilleTarifaireCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(SaisirGrilleTarifaireCommand request, CancellationToken cancellationToken)
    {
        var grille = await grilles.BrouillonPourAsync(request.AnneeScolaireId, request.Niveau.Trim(), cancellationToken);
        if (grille is null)
        {
            var creee = GrilleTarifaire.Creer(new EcoleId(courant.RequireEcoleId()), request.AnneeScolaireId, request.Niveau);
            if (creee.IsFailure)
            {
                return creee.Error;
            }

            grille = creee.Value;
            grilles.Add(grille);
        }

        var etapes = new List<Result> { grille.Vider() };
        etapes.AddRange(request.Frais.Select(f => grille.AjouterFrais(f.Type.VersDomaine(), f.Libelle, Money.FromXof(f.Montant), f.NombreEcheances, f.Obligatoire)));
        foreach (var r in request.Reductions)
        {
            var taux = Pourcentage.Depuis(r.Taux);
            etapes.Add(taux.IsFailure ? Result.Failure(taux.Error) : grille.AjouterReduction(r.Type.VersDomaine(), taux.Value, r.FraisConcernes.Select(x => x.VersDomaine()), r.RangMinimal));
        }

        var echec = etapes.FirstOrDefault(e => e.IsFailure);
        return echec is null ? grille.Id.Value : echec.Error;
    }
}
