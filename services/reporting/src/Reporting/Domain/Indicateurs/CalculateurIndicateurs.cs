using BuildingBlocks.Domain;
using Reporting.Domain.Projections;

namespace Reporting.Domain.Indicateurs;

/// <summary>Service de domaine : indicateurs d'une école à partir de ses projections, sur la période demandée par l'Application.</summary>
public static class CalculateurIndicateurs
{
    public static IndicateursEcole Calculer(
        EcoleId ecole,
        IEnumerable<EncaissementsParJour> encaissements,
        IEnumerable<SituationFinanciereEleve> situations,
        IEnumerable<EffectifClasse> effectifs,
        IEnumerable<MasseSalarialeMois> masses,
        IEnumerable<PresencesClasseMois> presences,
        IEnumerable<ResultatsClassePeriode> resultats)
    {
        var jours = DeLEcole(ecole, encaissements);
        var eleves = DeLEcole(ecole, situations);
        var classes = DeLEcole(ecole, effectifs);
        var salaires = DeLEcole(ecole, masses);
        var appels = DeLEcole(ecole, presences);
        var bulletins = DeLEcole(ecole, resultats);

        var encaisse = Somme(jours.Select(j => j.Net));
        var attendu = Somme(eleves.Select(e => e.Attendu - e.Annule));
        var impayes = eleves.Where(e => e.EstEnImpaye).ToList();
        var impayesParClasse = impayes
            .Where(e => e.Classe is not null)
            .GroupBy(e => e.Classe!.Value)
            .ToDictionary(g => g.Key, g => Somme(g.Select(e => e.ResteDu)));
        var masseSalariale = Somme(salaires.Select(s => s.Masse));
        var appelsTotaux = appels.Sum(a => a.Appels);
        var reussis = bulletins.Sum(r => r.Reussites);
        var notes = bulletins.Sum(r => r.Bulletins);

        return new IndicateursEcole(
            ecole.Value,
            encaisse,
            attendu,
            Taux(encaisse.Amount, attendu.Amount),
            Somme(impayes.Select(e => e.ResteDu)),
            impayesParClasse,
            classes.Sum(c => c.Effectif),
            masseSalariale,
            Taux(masseSalariale.Amount, encaisse.Amount),
            Taux(appels.Sum(a => a.AbsencesNonJustifiees), appelsTotaux),
            Taux(reussis, notes));
    }

    internal static decimal Taux(long numerateur, long denominateur) =>
        denominateur <= 0 ? 0m : decimal.Round(numerateur * 100m / denominateur, 1, MidpointRounding.AwayFromZero);

    internal static Money Somme(IEnumerable<Money> montants) => montants.Aggregate(Money.Zero(), (total, m) => total + m);

    private static List<T> DeLEcole<T>(EcoleId ecole, IEnumerable<T> projections)
        where T : ITenantOwned
    {
        ArgumentNullException.ThrowIfNull(projections);
        var liste = projections.ToList();
        if (liste.Any(p => p.TenantId != ecole.Value))
        {
            throw new ArgumentException("Les projections doivent toutes appartenir à l'école.", nameof(projections));
        }

        return liste;
    }
}
