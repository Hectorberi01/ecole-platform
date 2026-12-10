using BuildingBlocks.Domain;

namespace Reporting.Domain.Projections;

/// <summary>Résultats d'une classe pour une période : moyenne de classe et taux de réussite (moyenne ≥ 10), décisions de fin d'année.</summary>
public sealed class ResultatsClassePeriode : ITenantOwned
{
    public const int SeuilReussiteCentiemes = 1000;

    private ResultatsClassePeriode(Guid tenantId, Guid classe, Guid periode)
    {
        TenantId = tenantId;
        Classe = classe;
        Periode = periode;
    }

    public Guid TenantId { get; private set; }

    public Guid Classe { get; private set; }

    public Guid Periode { get; private set; }

    public int Bulletins { get; private set; }

    public long SommeMoyennesCentiemes { get; private set; }

    public int Reussites { get; private set; }

    public int Passages { get; private set; }

    public int Redoublements { get; private set; }

    public decimal? MoyenneClasse => Bulletins == 0 ? null : decimal.Round(SommeMoyennesCentiemes / 100m / Bulletins, 2, MidpointRounding.AwayFromZero);

    public decimal TauxReussite => Bulletins == 0 ? 0m : decimal.Round(Reussites * 100m / Bulletins, 1, MidpointRounding.AwayFromZero);

    public static ResultatsClassePeriode Ouvrir(EcoleId ecole, Guid classe, Guid periode) => new(ecole.Value, classe, periode);

    /// <summary>BulletinPublie ; un bulletin sans moyenne (aucune note) n'entre pas dans les taux.</summary>
    public void EnregistrerBulletin(int? moyenneCentiemes)
    {
        if (moyenneCentiemes is null)
        {
            return;
        }

        Bulletins++;
        SommeMoyennesCentiemes += moyenneCentiemes.Value;
        if (moyenneCentiemes.Value >= SeuilReussiteCentiemes)
        {
            Reussites++;
        }
    }

    /// <summary>DecisionConseilPrise (Passage ou Redoublement).</summary>
    public void EnregistrerDecision(bool passage)
    {
        if (passage)
        {
            Passages++;
        }
        else
        {
            Redoublements++;
        }
    }
}
