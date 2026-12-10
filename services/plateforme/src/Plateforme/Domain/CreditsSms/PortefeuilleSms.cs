using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.CreditsSms;

/// <summary>Crédits SMS achetés par une école (PL-02) et débités à chaque envoi. Un même envoi n'est débité qu'une fois.</summary>
public sealed class PortefeuilleSms : AggregateRoot<PortefeuilleSmsId>
{
    private readonly List<AchatPack> _achats = [];
    private readonly List<DebitSms> _debits = [];

    private PortefeuilleSms(PortefeuilleSmsId id, EcoleId ecole, SeuilAlerte seuil)
        : base(id)
    {
        Ecole = ecole;
        Seuil = seuil;
        Solde = SoldeCredits.Zero;
    }

    public EcoleId Ecole { get; private set; }

    public SoldeCredits Solde { get; private set; }

    public SeuilAlerte Seuil { get; private set; }

    public IReadOnlyCollection<AchatPack> Achats => _achats.AsReadOnly();

    public IReadOnlyCollection<DebitSms> Debits => _debits.AsReadOnly();

    public static PortefeuilleSms Ouvrir(EcoleId ecole, SeuilAlerte seuil)
    {
        ArgumentNullException.ThrowIfNull(seuil);
        return new PortefeuilleSms(PortefeuilleSmsId.Nouveau(), ecole, seuil);
    }

    public Result Acheter(int credits, Money prix, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (credits <= 0)
        {
            return Result.Failure(CreditsSmsErrors.QuantiteInvalide);
        }

        if (prix.Amount < 0 || prix.Currency != Money.Xof)
        {
            return Result.Failure(CreditsSmsErrors.PrixInvalide);
        }

        var achat = AchatPack.Creer(credits, prix, temps.GetUtcNow());
        _achats.Add(achat);
        Solde = Solde.Plus(credits);
        Raise(new CreditsSmsAchetes(Id, Ecole, credits, Solde.Valeur, achat.AcheteLe));
        return Result.Success();
    }

    /// <summary>Débit idempotent par référence ; SeuilCreditsSmsAtteint est levé au passage sous le seuil, pas à chaque envoi.</summary>
    public Result Debiter(int credits, Guid reference, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (credits <= 0)
        {
            return Result.Failure(CreditsSmsErrors.QuantiteInvalide);
        }

        if (reference == Guid.Empty)
        {
            return Result.Failure(CreditsSmsErrors.ReferenceObligatoire);
        }

        if (_debits.Any(d => d.Reference == reference))
        {
            return Result.Success();
        }

        if (credits > Solde.Valeur)
        {
            return Result.Failure(CreditsSmsErrors.SoldeInsuffisant);
        }

        var avant = Solde.Valeur;
        var debit = DebitSms.Creer(credits, reference, temps.GetUtcNow());
        _debits.Add(debit);
        Solde = Solde.Moins(credits);
        if (avant > Seuil.Valeur && Solde.Valeur <= Seuil.Valeur)
        {
            Raise(new SeuilCreditsSmsAtteint(Id, Ecole, Solde.Valeur, debit.DebiteLe));
        }

        return Result.Success();
    }

    public void ChangerSeuil(SeuilAlerte seuil)
    {
        ArgumentNullException.ThrowIfNull(seuil);
        Seuil = seuil;
    }
}
