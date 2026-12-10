using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Eleves;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Application.Mobilite.Commands.DemanderTransfert;

internal sealed class DemanderTransfertHandler(
    IEleveRepository eleves,
    IDemandeTransfertRepository demandes,
    IAnnuaireEcoles annuaire,
    AccesParent acces,
    TimeProvider temps) : ICommandHandler<DemanderTransfertCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(DemanderTransfertCommand request, CancellationToken cancellationToken)
    {
        var eleve = await eleves.GetAsync(new EleveId(request.EleveId), cancellationToken);
        if (eleve is null)
        {
            return ScolariteErrors.EleveIntrouvable;
        }

        if (acces.AgitEnParent && !await acces.EstTuteurDeAsync(eleve, cancellationToken))
        {
            return ScolariteErrors.PasTuteur;
        }

        var origine = new EcoleId(eleve.TenantId);
        var accueil = new EcoleId(request.EcoleAccueilId);
        if (!await annuaire.ExisteAsync(accueil, cancellationToken))
        {
            return ScolariteErrors.EcoleInconnue;
        }

        var memeGroupe = await annuaire.MemeGroupeAsync(origine, accueil, cancellationToken);
        var demande = DemandeTransfert.Demander(eleve.IdentiteEleveId, origine, eleve.Id, accueil, memeGroupe, temps);
        if (demande.IsFailure)
        {
            return demande.Error;
        }

        demandes.Add(demande.Value);
        return demande.Value.Id.Value;
    }
}
