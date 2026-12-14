using System.Globalization;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain;
using Evaluation.Contracts.V1;
using Finance.Contracts.V1;
using Reporting.Application.Abstractions;
using Reporting.Domain.Projections;
using Rh.Contracts.V1;
using Scolarite.Contracts.V1;
using VieScolaire.Contracts.V1;

namespace Reporting.Application.IntegrationEvents;

/// <summary>Met à jour les projections (enregistrées avec l'inbox, un seul traitement par événement).</summary>
internal sealed class Projections(IProjectionStore store) :
    IIntegrationEventHandler<PaiementRecu>,
    IIntegrationEventHandler<RecuAnnule>,
    IIntegrationEventHandler<EcheancierCree>,
    IIntegrationEventHandler<EcheancesAnnulees>,
    IIntegrationEventHandler<FraisAjoutes>,
    IIntegrationEventHandler<EcheanceEnRetard>,
    IIntegrationEventHandler<EleveInscrit>,
    IIntegrationEventHandler<EleveReinscrit>,
    IIntegrationEventHandler<EleveChangeDeClasse>,
    IIntegrationEventHandler<EleveTransfere>,
    IIntegrationEventHandler<EleveAccueilliParTransfert>,
    IIntegrationEventHandler<PaieValidee>,
    IIntegrationEventHandler<AppelValide>,
    IIntegrationEventHandler<AbsenceJustifiee>,
    IIntegrationEventHandler<BulletinPublie>
{
    public async Task HandleAsync(PaiementRecu data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        var (ecole, montant) = (Ecole(context), new Money(data.Montant, data.Devise));
        (await Jour(ecole, DateOnly.FromDateTime(data.RecuLe.UtcDateTime), cancellationToken)).EnregistrerPaiement(montant);
        (await Eleve(ecole, data.EleveId, cancellationToken)).Encaisser(montant);
    }

    public async Task HandleAsync(RecuAnnule data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        var (ecole, montant) = (Ecole(context), new Money(data.Montant, data.Devise));
        (await Jour(ecole, DateOnly.FromDateTime(data.AnnuleLe.UtcDateTime), cancellationToken)).EnregistrerAnnulation(montant);
        (await Eleve(ecole, data.EleveId, cancellationToken)).AnnulerEncaissement(montant);
    }

    public async Task HandleAsync(EcheancierCree data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        (await Eleve(Ecole(context), data.EleveId, cancellationToken)).Facturer(new Money(data.Total, data.Devise));

    public async Task HandleAsync(EcheancesAnnulees data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        (await Eleve(Ecole(context), data.EleveId, cancellationToken)).AnnulerEcheances(new Money(data.MontantAnnule, data.Devise));

    public async Task HandleAsync(FraisAjoutes data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        (await Eleve(Ecole(context), data.EleveId, cancellationToken)).Facturer(new Money(data.Montant, data.Devise));

    public async Task HandleAsync(EcheanceEnRetard data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        (await Eleve(Ecole(context), data.EleveId, cancellationToken)).SignalerRetard();

    public async Task HandleAsync(EleveInscrit data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        var ecole = Ecole(context);
        (await Classe(ecole, data.ClasseId, cancellationToken)).Inscrire(data.ParTransfert);
        (await Eleve(ecole, data.EleveId, cancellationToken)).Classer(data.ClasseId);
    }

    public async Task HandleAsync(EleveReinscrit data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        var ecole = Ecole(context);
        (await Classe(ecole, data.ClasseId, cancellationToken)).Reinscrire();
        (await Eleve(ecole, data.EleveId, cancellationToken)).Classer(data.ClasseId);
    }

    public async Task HandleAsync(EleveChangeDeClasse data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        var ecole = Ecole(context);
        (await Classe(ecole, data.AncienneClasseId, cancellationToken)).Deplacer(entree: false);
        (await Classe(ecole, data.NouvelleClasseId, cancellationToken)).Deplacer(entree: true);
        (await Eleve(ecole, data.EleveId, cancellationToken)).Classer(data.NouvelleClasseId);
    }

    public async Task HandleAsync(EleveTransfere data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        var ecole = new EcoleId(data.EcoleOrigineId);
        (await Mois(ecole, data.TransfereLe, cancellationToken)).EnregistrerSortie();
        if ((await Eleve(ecole, data.EleveOrigineId, cancellationToken)).Classe is { } classe)
        {
            (await Classe(ecole, classe, cancellationToken)).Retirer(parTransfert: true);
        }
    }

    /// <summary>L'arrivée en classe est comptée par EleveInscrit (ParTransfert) ; ici le mouvement du mois.</summary>
    public async Task HandleAsync(EleveAccueilliParTransfert data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        (await Mois(new EcoleId(data.EcoleAccueilId), data.AccueilliLe, cancellationToken)).EnregistrerEntree();

    public async Task HandleAsync(PaieValidee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        var ecole = Ecole(context);
        var masse = await store.ObtenirAsync(ecole, Cle($"paie:{data.Annee}-{data.Mois}"), () => MasseSalarialeMois.Ouvrir(ecole, data.Annee, data.Mois), cancellationToken);
        masse.Enregistrer(new Money(data.MasseSalariale, data.Devise), data.NombreBulletins);
    }

    public async Task HandleAsync(AppelValide data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        var ecole = Ecole(context);
        var cle = Cle($"presences:{data.ClasseId}:{data.Date.Year}-{data.Date.Month}");
        var presences = await store.ObtenirAsync(ecole, cle, () => PresencesClasseMois.Ouvrir(ecole, data.ClasseId, data.Date.Year, data.Date.Month), cancellationToken);
        presences.EnregistrerAppel(data.Presents, data.Absents, data.Retards);
    }

    /// <summary>Anciens messages sans classe ni date : ignorés.</summary>
    public async Task HandleAsync(AbsenceJustifiee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        if (data.ClasseId is not { } classe || data.Date is not { } date)
        {
            return;
        }

        var ecole = Ecole(context);
        var cle = Cle($"presences:{classe}:{date.Year}-{date.Month}");
        var presences = await store.ObtenirAsync(ecole, cle, () => PresencesClasseMois.Ouvrir(ecole, classe, date.Year, date.Month), cancellationToken);
        presences.JustifierAbsence();
    }

    public async Task HandleAsync(BulletinPublie data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        var ecole = Ecole(context);
        var resultats = await store.ObtenirAsync(
            ecole, Cle($"resultats:{data.ClasseId}:{data.PeriodeId}"), () => ResultatsClassePeriode.Ouvrir(ecole, data.ClasseId, data.PeriodeId), cancellationToken);
        resultats.EnregistrerBulletin(data.MoyenneCentiemes);
    }

    private static EcoleId Ecole(IntegrationEventContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return new EcoleId(context.TenantId);
    }

    private static string Cle(FormattableString cle) => cle.ToString(CultureInfo.InvariantCulture);

    private Task<EncaissementsParJour> Jour(EcoleId ecole, DateOnly jour, CancellationToken ct) =>
        store.ObtenirAsync(ecole, Cle($"jour:{jour:yyyy-MM-dd}"), () => EncaissementsParJour.Ouvrir(ecole, jour), ct);

    private Task<SituationFinanciereEleve> Eleve(EcoleId ecole, Guid eleve, CancellationToken ct) =>
        store.ObtenirAsync(ecole, Cle($"eleve:{eleve}"), () => SituationFinanciereEleve.Ouvrir(ecole, eleve), ct);

    private Task<EffectifClasse> Classe(EcoleId ecole, Guid classe, CancellationToken ct) =>
        store.ObtenirAsync(ecole, Cle($"classe:{classe}"), () => EffectifClasse.Ouvrir(ecole, classe), ct);

    private Task<MouvementsTransfertMois> Mois(EcoleId ecole, DateTimeOffset date, CancellationToken ct) =>
        store.ObtenirAsync(ecole, Cle($"transferts:{date.Year}-{date.Month}"), () => MouvementsTransfertMois.Ouvrir(ecole, date.Year, date.Month), ct);
}
