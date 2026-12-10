using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.FacturationSaas;

/// <summary>Facture de HBA à une école (PL-02) : brouillon, puis émise et figée ; payée quand le reste dû tombe à zéro.</summary>
public sealed class FactureSaas : AggregateRoot<FactureSaasId>
{
    private readonly List<LigneFacture> _lignes = [];
    private readonly List<Avoir> _avoirs = [];

    private FactureSaas(FactureSaasId id, EcoleId ecole, NumeroFacture numero)
        : base(id)
    {
        Ecole = ecole;
        Numero = numero;
        Statut = StatutFactureSaas.Brouillon;
        Paye = Money.Zero();
    }

    public EcoleId Ecole { get; private set; }

    public NumeroFacture Numero { get; private set; }

    public StatutFactureSaas Statut { get; private set; }

    public DateTimeOffset? EmiseLe { get; private set; }

    public DateOnly? Echeance { get; private set; }

    public Money Paye { get; private set; }

    public IReadOnlyCollection<LigneFacture> Lignes => _lignes.AsReadOnly();

    public IReadOnlyCollection<Avoir> Avoirs => _avoirs.AsReadOnly();

    public Money Total => _lignes.Aggregate(Money.Zero(), (total, ligne) => total + ligne.Total);

    public Money ResteDu => _avoirs.Aggregate(Total - Paye, (reste, avoir) => reste - avoir.Montant);

    public static FactureSaas Creer(EcoleId ecole, NumeroFacture numero)
    {
        ArgumentNullException.ThrowIfNull(numero);
        return new FactureSaas(FactureSaasId.Nouveau(), ecole, numero);
    }

    public Result AjouterLigne(string libelle, int quantite, Money prixUnitaire)
    {
        if (Statut != StatutFactureSaas.Brouillon)
        {
            return Result.Failure(FacturationSaasErrors.FactureFigee);
        }

        if (string.IsNullOrWhiteSpace(libelle) || quantite <= 0 || prixUnitaire.Amount <= 0 || prixUnitaire.Currency != Money.Xof)
        {
            return Result.Failure(FacturationSaasErrors.LigneInvalide);
        }

        _lignes.Add(LigneFacture.Creer(libelle, quantite, prixUnitaire));
        return Result.Success();
    }

    public Result Emettre(DateOnly echeance, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutFactureSaas.Brouillon)
        {
            return Result.Failure(FacturationSaasErrors.TransitionInterdite(Statut, StatutFactureSaas.Emise));
        }

        if (_lignes.Count == 0)
        {
            return Result.Failure(FacturationSaasErrors.FactureVide);
        }

        var maintenant = temps.GetUtcNow();
        if (echeance < DateOnly.FromDateTime(maintenant.UtcDateTime))
        {
            return Result.Failure(FacturationSaasErrors.EcheanceInvalide);
        }

        Statut = StatutFactureSaas.Emise;
        EmiseLe = maintenant;
        Echeance = echeance;
        Raise(new FactureSaasEmise(Id, Ecole, Numero.Valeur, Total, echeance, maintenant));
        return Result.Success();
    }

    /// <summary>Paiement partiel accepté ; jamais au-delà du reste dû.</summary>
    public Result EnregistrerPaiement(Money montant, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var verification = VerifierMontant(montant, StatutFactureSaas.Payee);
        if (verification.IsFailure)
        {
            return verification;
        }

        Paye += montant;
        SolderSiPayee(temps.GetUtcNow());
        return Result.Success();
    }

    public Result AccorderAvoir(Money montant, string motif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var verification = VerifierMontant(montant, StatutFactureSaas.Payee);
        if (verification.IsFailure)
        {
            return verification;
        }

        if (string.IsNullOrWhiteSpace(motif))
        {
            return Result.Failure(FacturationSaasErrors.MotifObligatoire);
        }

        var maintenant = temps.GetUtcNow();
        _avoirs.Add(Avoir.Creer(montant, motif, maintenant));
        SolderSiPayee(maintenant);
        return Result.Success();
    }

    public Result MarquerEnRetard(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutFactureSaas.Emise)
        {
            return Result.Failure(FacturationSaasErrors.TransitionInterdite(Statut, StatutFactureSaas.EnRetard));
        }

        var maintenant = temps.GetUtcNow();
        if (DateOnly.FromDateTime(maintenant.UtcDateTime) <= Echeance)
        {
            return Result.Failure(FacturationSaasErrors.PasEncoreEchue);
        }

        Statut = StatutFactureSaas.EnRetard;
        Raise(new FactureSaasEnRetard(Id, Ecole, ResteDu, maintenant));
        return Result.Success();
    }

    private Result VerifierMontant(Money montant, StatutFactureSaas vers)
    {
        if (Statut is not (StatutFactureSaas.Emise or StatutFactureSaas.EnRetard))
        {
            return Result.Failure(FacturationSaasErrors.TransitionInterdite(Statut, vers));
        }

        return montant.Amount > 0 && montant.Currency == Money.Xof && montant.Amount <= ResteDu.Amount
            ? Result.Success()
            : Result.Failure(FacturationSaasErrors.MontantInvalide);
    }

    private void SolderSiPayee(DateTimeOffset maintenant)
    {
        if (ResteDu.Amount == 0)
        {
            Statut = StatutFactureSaas.Payee;
            Raise(new FactureSaasPayee(Id, Ecole, maintenant));
        }
    }
}
