using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Finance.Domain.Encaissement;
using Finance.Domain.Tarification;

namespace Finance.Domain.Facturation;

/// <summary>Échéances d'un élève pour une année (FI-02), générées depuis ses frais nets. Les paiements y sont imputés.</summary>
public sealed class Echeancier : AggregateRoot<EcheancierId>, ITenantOwned
{
    private readonly List<Echeance> _echeances = [];

    private Echeancier(EcheancierId id, Guid tenantId, Guid eleve, Guid anneeScolaire, Guid inscription)
        : base(id)
    {
        TenantId = tenantId;
        Eleve = eleve;
        AnneeScolaire = anneeScolaire;
        Inscription = inscription;
    }

    public Guid TenantId { get; private set; }

    /// <summary>EleveId de Scolarite.</summary>
    public Guid Eleve { get; private set; }

    public Guid AnneeScolaire { get; private set; }

    /// <summary>InscriptionId de Scolarite, validée quand les frais d'inscription sont soldés.</summary>
    public Guid Inscription { get; private set; }

    public IReadOnlyCollection<Echeance> Echeances => _echeances.AsReadOnly();

    public TotalDu TotalDu => TotalDu.De(_echeances.Where(e => e.EstOuverte).Aggregate(Money.Zero(), (total, e) => total + e.Reste));

    /// <summary>Reste dû sur les échéances en retard (relances).</summary>
    public Money ResteEnRetard => _echeances.Where(e => e.Statut == StatutEcheance.EnRetard).Aggregate(Money.Zero(), (total, e) => total + e.Reste);

    /// <summary>Date limite de la plus ancienne échéance en retard.</summary>
    public DateOnly? EnRetardDepuis => _echeances.Where(e => e.Statut == StatutEcheance.EnRetard).Select(e => (DateOnly?)e.DateLimite).Min();

    public bool FraisInscriptionSoldes => _echeances.Any(e => e.Type == TypeFrais.Inscription && e.Statut == StatutEcheance.Payee);

    /// <summary>
    /// Une échéance par tranche : la tranche k d'un frais tombe à datesTranches[k] ; l'inscription tombe à la première date.
    /// Le reste de la division va à la première tranche, pour ne jamais perdre un franc.
    /// </summary>
    public static Result<Echeancier> Generer(
        EcoleId ecole, Guid eleve, Guid anneeScolaire, Guid inscription, IReadOnlyCollection<FraisNet> frais, IReadOnlyList<DateOnly> datesTranches, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(frais);
        ArgumentNullException.ThrowIfNull(datesTranches);
        ArgumentNullException.ThrowIfNull(temps);
        var aPayer = frais.Where(f => f.Net.Amount > 0).ToList();
        if (aPayer.Count == 0)
        {
            return FacturationErrors.AucunFrais;
        }

        var ordonnees = datesTranches.Zip(datesTranches.Skip(1)).All(paire => paire.First < paire.Second);
        if (!ordonnees || aPayer.Max(f => f.NombreEcheances) > datesTranches.Count)
        {
            return FacturationErrors.DatesInsuffisantes;
        }

        var echeancier = new Echeancier(EcheancierId.Nouveau(), ecole.Value, eleve, anneeScolaire, inscription);
        var numero = 0;
        foreach (var f in aPayer.OrderBy(f => f.Type != TypeFrais.Inscription).ThenBy(f => f.Type))
        {
            var tranche = f.Net.Amount / f.NombreEcheances;
            var reste = f.Net.Amount % f.NombreEcheances;
            for (var k = 0; k < f.NombreEcheances; k++)
            {
                var montant = new Money(tranche + (k == 0 ? reste : 0), f.Net.Currency);
                var libelle = f.NombreEcheances == 1 ? f.Libelle : $"{f.Libelle} ({k + 1}/{f.NombreEcheances})";
                echeancier._echeances.Add(Echeance.Creer(++numero, f.Type, libelle, montant, datesTranches[k]));
            }
        }

        var total = echeancier._echeances.Aggregate(Money.Zero(), (somme, e) => somme + e.Montant);
        echeancier.Raise(new EcheancierCree(echeancier.Id, eleve, anneeScolaire, total, echeancier._echeances.Count, temps.GetUtcNow()));
        return echeancier;
    }

    /// <summary>Appelé par ImputeurPaiement ; FraisInscriptionPayes est levé quand l'échéance d'inscription est soldée.</summary>
    public Result Imputer(EcheanceId echeance, Money montant, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var cible = _echeances.SingleOrDefault(e => e.Id == echeance);
        if (cible is null)
        {
            return Result.Failure(FacturationErrors.EcheanceIntrouvable);
        }

        if (!cible.EstOuverte)
        {
            return Result.Failure(FacturationErrors.EcheanceFermee);
        }

        if (montant.Amount <= 0 || montant.Amount > cible.Reste.Amount || montant.Currency != cible.Montant.Currency)
        {
            return Result.Failure(FacturationErrors.ImputationInvalide);
        }

        cible.Imputer(montant);
        if (cible.Type == TypeFrais.Inscription && cible.Statut == StatutEcheance.Payee)
        {
            Raise(new FraisInscriptionPayes(Id, Eleve, Inscription, temps.GetUtcNow()));
        }

        return Result.Success();
    }

    /// <summary>Contre-écriture d'un reçu annulé.</summary>
    public Result RetirerImputation(EcheanceId echeance, Money montant, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var cible = _echeances.SingleOrDefault(e => e.Id == echeance);
        if (cible is null)
        {
            return Result.Failure(FacturationErrors.EcheanceIntrouvable);
        }

        if (montant.Amount <= 0 || montant.Amount > cible.MontantPaye.Amount)
        {
            return Result.Failure(FacturationErrors.RetraitInvalide);
        }

        cible.Retirer(montant, DateOnly.FromDateTime(temps.GetUtcNow().UtcDateTime));
        return Result.Success();
    }

    /// <summary>Tâche quotidienne : chaque échéance dépassée et non soldée passe en retard une seule fois.</summary>
    public int MarquerLesRetards(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var maintenant = temps.GetUtcNow();
        var aujourdHui = DateOnly.FromDateTime(maintenant.UtcDateTime);
        var enRetard = _echeances.Where(e => e.Statut == StatutEcheance.AVenir && e.DateLimite < aujourdHui).ToList();
        foreach (var echeance in enRetard)
        {
            echeance.PasserEnRetard();
            Raise(new EcheanceEnRetard(Id, echeance.Id, Eleve, echeance.Reste, echeance.DateLimite, maintenant));
        }

        return enRetard.Count;
    }

    /// <summary>Départ de l'élève (transfert) : les échéances qui tombent après la date sont annulées, le solde dû avant reste exigible.</summary>
    public Result AnnulerEcheancesFutures(DateOnly apres, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var futures = _echeances.Where(e => e.EstOuverte && e.DateLimite > apres).ToList();
        var annule = futures.Aggregate(Money.Zero(), (total, e) => total + e.Annuler());
        if (futures.Count > 0)
        {
            Raise(new EcheancesAnnulees(Id, Eleve, futures.Count, annule, temps.GetUtcNow()));
        }

        return Result.Success();
    }

    /// <summary>
    /// Réduction accordée en cours d'année (motif obligatoire) : le reste dû du frais baisse,
    /// en partant de la dernière échéance ouverte ; ce qui est payé reste acquis.
    /// </summary>
    public Result AccorderReduction(TypeFrais type, Money montant, string motif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (string.IsNullOrWhiteSpace(motif))
        {
            return Result.Failure(FacturationErrors.MotifObligatoire);
        }

        var ouvertes = _echeances.Where(e => e.Type == type && e.EstOuverte).OrderByDescending(e => e.Numero).ToList();
        var resteDu = ouvertes.Aggregate(Money.Zero(montant.Currency), (total, e) => total + e.Reste);
        if (montant.Amount <= 0 || montant.Amount > resteDu.Amount)
        {
            return Result.Failure(FacturationErrors.ReductionInvalide);
        }

        var aReduire = montant;
        foreach (var echeance in ouvertes.TakeWhile(_ => aReduire.Amount > 0))
        {
            var part = new Money(Math.Min(aReduire.Amount, echeance.Reste.Amount), montant.Currency);
            echeance.Reduire(part);
            aReduire -= part;
        }

        Raise(new ReductionAccordee(Id, Eleve, type, montant, motif.Trim(), temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>
    /// Frais facultatifs changés en cours d'année : un frais ajouté est facturé en tranches (jamais avant aujourd'hui) ;
    /// un frais retiré voit ses échéances ouvertes annulées, ce qui est payé reste acquis.
    /// </summary>
    public Result ChangerFraisFacultatifs(IReadOnlyCollection<TypeFrais> facultatifs, IReadOnlyCollection<FraisNet> choisis, IReadOnlyList<DateOnly> datesTranches, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(facultatifs);
        ArgumentNullException.ThrowIfNull(choisis);
        ArgumentNullException.ThrowIfNull(datesTranches);
        ArgumentNullException.ThrowIfNull(temps);
        if (choisis.Any(f => !facultatifs.Contains(f.Type)) || choisis.Any(f => f.NombreEcheances > datesTranches.Count))
        {
            return Result.Failure(FacturationErrors.FraisFacultatifInvalide);
        }

        var aujourdhui = DateOnly.FromDateTime(temps.GetUtcNow().UtcDateTime);
        var retires = _echeances.Where(e => e.EstOuverte && facultatifs.Contains(e.Type) && choisis.All(f => f.Type != e.Type)).ToList();
        var annule = retires.Aggregate(Money.Zero(), (total, e) => total + e.Annuler());
        if (retires.Count > 0)
        {
            Raise(new EcheancesAnnulees(Id, Eleve, retires.Count, annule, temps.GetUtcNow()));
        }

        var numero = _echeances.Count == 0 ? 0 : _echeances.Max(e => e.Numero);
        foreach (var f in choisis.Where(f => f.Net.Amount > 0 && _echeances.All(e => e.Type != f.Type || e.Statut == StatutEcheance.Annulee)))
        {
            var tranche = f.Net.Amount / f.NombreEcheances;
            var reste = f.Net.Amount % f.NombreEcheances;
            for (var k = 0; k < f.NombreEcheances; k++)
            {
                var montant = new Money(tranche + (k == 0 ? reste : 0), f.Net.Currency);
                var libelle = f.NombreEcheances == 1 ? f.Libelle : $"{f.Libelle} ({k + 1}/{f.NombreEcheances})";
                var date = datesTranches[k] < aujourdhui ? aujourdhui : datesTranches[k];
                _echeances.Add(Echeance.Creer(++numero, f.Type, libelle, montant, date));
            }

            Raise(new FraisAjoutes(Id, Eleve, f.Net, f.NombreEcheances, temps.GetUtcNow()));
        }

        return Result.Success();
    }
}
