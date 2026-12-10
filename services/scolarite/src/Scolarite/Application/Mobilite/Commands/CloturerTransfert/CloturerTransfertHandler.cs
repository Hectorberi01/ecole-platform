using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Inscriptions;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Application.Mobilite.Commands.CloturerTransfert;

internal sealed class CloturerTransfertHandler(
    IDemandeTransfertRepository demandes,
    IEleveRepository eleves,
    IIdentiteEleveRepository identites,
    IInscriptionRepository inscriptions,
    TimeProvider temps) : ICommandHandler<CloturerTransfertCommand, Result>
{
    public async Task<Result> Handle(CloturerTransfertCommand request, CancellationToken cancellationToken)
    {
        var demande = await demandes.GetAsync(new DemandeTransfertId(request.DemandeTransfertId), cancellationToken);
        if (demande is null)
        {
            return Result.Failure(ScolariteErrors.TransfertIntrouvable);
        }

        if (demande.Statut is StatutTransfert.Transfere or StatutTransfert.Accueilli)
        {
            return Result.Success();
        }

        var origine = await eleves.GetAsync(demande.EleveOrigine, cancellationToken);
        var identite = await identites.GetAsync(demande.IdentiteEleve, cancellationToken);
        if (origine is null || identite is null)
        {
            return Result.Failure(ScolariteErrors.EleveIntrouvable);
        }

        // Paiements, sanctions et données médicales ne partent jamais.
        var dossier = DossierTransfert.Composer(Enum.GetValues<ElementDossier>());
        var etape = dossier.IsSuccess ? demande.TransfererDossier(dossier.Value, origine.EtatCivil, temps) : Result.Failure(dossier.Error);
        etape = etape.IsSuccess ? demande.CloturerALOrigine(temps) : etape;
        if (etape.IsFailure)
        {
            return etape;
        }

        foreach (var enCours in (await inscriptions.DeLEleveAsync(origine.Id, cancellationToken)).Where(i => i.Statut == StatutInscription.Validee))
        {
            enCours.MarquerTransferee(temps);
        }

        return identite.EnregistrerDepart(demande.EcoleOrigine, DateOnly.FromDateTime(temps.GetUtcNow().UtcDateTime));
    }
}
