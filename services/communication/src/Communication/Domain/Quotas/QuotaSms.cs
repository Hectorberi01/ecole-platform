using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Communication.Domain.Quotas;

/// <summary>
/// Crédits SMS de l'école côté envoi (CO-03), en deux compartiments : le quota INCLUS dans l'offre, remis à niveau chaque mois,
/// consommé en premier ; puis les crédits ACHETÉS (packs de la Plateforme), qui se reportent. La Plateforme tient le registre
/// des crédits achetés : seuls les segments imputés aux achats lui sont signalés.
/// </summary>
public sealed class QuotaSms : AggregateRoot<QuotaSmsId>, ITenantOwned
{
    private QuotaSms(QuotaSmsId id, Guid tenantId)
        : base(id)
    {
        TenantId = tenantId;
    }

    public Guid TenantId { get; private set; }

    /// <summary>Quota mensuel de l'offre en cours.</summary>
    public int InclusMensuel { get; private set; }

    public int InclusRestant { get; private set; }

    public int Achetes { get; private set; }

    /// <summary>Premier jour du mois du dernier renouvellement du quota inclus.</summary>
    public DateOnly? MoisRenouvele { get; private set; }

    public SoldeSms Solde => SoldeSms.De(InclusRestant + Achetes);

    public static QuotaSms Ouvrir(EcoleId ecole) => new(QuotaSmsId.Nouveau(), ecole.Value);

    /// <summary>Crédits achetés : ajoutés au compartiment des achats.</summary>
    public Result Crediter(int segments)
    {
        if (segments <= 0)
        {
            return Result.Failure(QuotasErrors.QuantiteInvalide);
        }

        Achetes = checked(Achetes + segments);
        return Result.Success();
    }

    /// <summary>Offre activée ou renouvelée : nouveau quota mensuel, disponible tout de suite pour le mois en cours.</summary>
    public Result DefinirInclus(int parMois, DateOnly jour)
    {
        if (parMois < 0)
        {
            return Result.Failure(QuotasErrors.QuantiteInvalide);
        }

        InclusMensuel = parMois;
        InclusRestant = parMois;
        MoisRenouvele = DebutDeMois(jour);
        return Result.Success();
    }

    /// <summary>Nouveau mois : le quota inclus repart à son niveau (sans report). Idempotent dans le mois.</summary>
    public bool Renouveler(DateOnly jour)
    {
        var mois = DebutDeMois(jour);
        if (MoisRenouvele == mois)
        {
            return false;
        }

        InclusRestant = InclusMensuel;
        MoisRenouvele = mois;
        return true;
    }

    /// <summary>Quota inclus d'abord, achats ensuite. QuotaSmsEpuise est levé quand le solde tombe à zéro, ou quand un envoi est refusé.</summary>
    public Result<ImputationSms> Consommer(int segments, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (segments <= 0)
        {
            return QuotasErrors.QuantiteInvalide;
        }

        if (!Solde.PermetDEnvoyer(segments))
        {
            Raise(new QuotaSmsEpuise(Id, TenantId, temps.GetUtcNow()));
            return QuotasErrors.QuotaEpuise;
        }

        var inclus = Math.Min(segments, InclusRestant);
        var imputation = new ImputationSms(inclus, segments - inclus);
        InclusRestant -= imputation.Inclus;
        Achetes -= imputation.Achetes;
        if (Solde.Valeur == 0)
        {
            Raise(new QuotaSmsEpuise(Id, TenantId, temps.GetUtcNow()));
        }

        return imputation;
    }

    /// <summary>Envoi échoué : les segments réservés reviennent dans leurs compartiments.</summary>
    public void Restituer(ImputationSms imputation)
    {
        ArgumentNullException.ThrowIfNull(imputation);
        InclusRestant += imputation.Inclus;
        Achetes += imputation.Achetes;
    }

    private static DateOnly DebutDeMois(DateOnly jour) => new(jour.Year, jour.Month, 1);
}
