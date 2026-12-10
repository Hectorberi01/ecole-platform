using BuildingBlocks.Domain;

namespace Reporting.Domain.Projections;

/// <summary>Masse salariale d'un mois (PaieValidee) : une paie validée est figée, la valeur reçue fait foi.</summary>
public sealed class MasseSalarialeMois : ITenantOwned
{
    private MasseSalarialeMois(Guid tenantId, int annee, int mois)
    {
        TenantId = tenantId;
        Annee = annee;
        Mois = mois;
        Masse = Money.Zero();
    }

    public Guid TenantId { get; private set; }

    public int Annee { get; private set; }

    public int Mois { get; private set; }

    public Money Masse { get; private set; }

    public int Bulletins { get; private set; }

    public static MasseSalarialeMois Ouvrir(EcoleId ecole, int annee, int mois)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(mois, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(mois, 12);
        return new MasseSalarialeMois(ecole.Value, annee, mois);
    }

    public void Enregistrer(Money masse, int bulletins)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bulletins);
        Masse = masse;
        Bulletins = bulletins;
    }
}
