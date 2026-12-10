using Evaluation.Domain.Programme;

namespace Evaluation.Domain.Calcul;

/// <summary>Service de domaine (EV-03) : moyennes par matière, moyenne générale, rangs et moyenne annuelle.</summary>
public static class CalculateurMoyennes
{
    /// <summary>
    /// Moyenne d'un élève dans une matière : moyenne des notes de chaque type (sur 20), pondérée par les poids du plan.
    /// Un type sans note ne compte pas (les autres poids sont ramenés à 100). Absences ignorées. Null : aucune note.
    /// </summary>
    public static Moyenne? MoyenneMatiere(Guid eleve, IEnumerable<Notes.Evaluation> evaluations, PoidsTypesEvaluation poids, RegleArrondi regle)
    {
        ArgumentNullException.ThrowIfNull(evaluations);
        ArgumentNullException.ThrowIfNull(poids);
        ArgumentNullException.ThrowIfNull(regle);
        var parType = evaluations
            .Select(e => (e.Type, Note: e.Notes.SingleOrDefault(n => n.Id == eleve)?.Note))
            .Where(x => x.Note is not null)
            .GroupBy(x => x.Type)
            .Select(g => (Poids: poids.De(g.Key), Moyenne: g.Average(x => x.Note!.Sur20)))
            .Where(x => x.Poids > 0)
            .ToList();
        if (parType.Count == 0)
        {
            return null;
        }

        var brute = parType.Sum(x => x.Moyenne * x.Poids) / parType.Sum(x => x.Poids);
        return Moyenne.Calculee(brute, regle);
    }

    /// <summary>Moyenne pondérée par les coefficients ; une matière sans moyenne ne compte pas.</summary>
    public static Moyenne? MoyenneGenerale(IEnumerable<(Moyenne? Moyenne, Coefficient Coefficient)> matieres, RegleArrondi regle)
    {
        ArgumentNullException.ThrowIfNull(matieres);
        ArgumentNullException.ThrowIfNull(regle);
        var notees = matieres.Where(m => m.Moyenne is not null).ToList();
        if (notees.Count == 0)
        {
            return null;
        }

        var brute = notees.Sum(m => m.Moyenne!.Valeur * m.Coefficient.Valeur) / notees.Sum(m => m.Coefficient.Valeur);
        return Moyenne.Calculee(brute, regle);
    }

    /// <summary>Rangs par moyenne décroissante, sur les élèves qui ont une moyenne.</summary>
    public static IReadOnlyDictionary<Guid, Rang> Rangs(IReadOnlyDictionary<Guid, Moyenne> moyennes)
    {
        ArgumentNullException.ThrowIfNull(moyennes);
        var effectif = moyennes.Count;
        var rangs = new Dictionary<Guid, Rang>();
        foreach (var eleve in moyennes)
        {
            var mieuxClasses = moyennes.Count(m => m.Value.Valeur > eleve.Value.Valeur);
            var exAequo = moyennes.Count(m => m.Value.Valeur == eleve.Value.Valeur) > 1;
            rangs[eleve.Key] = new Rang(mieuxClasses + 1, effectif, exAequo);
        }

        return rangs;
    }

    /// <summary>Moyenne des périodes, y compris celles d'une autre école quand l'école l'accepte (transfert).</summary>
    public static Moyenne? MoyenneAnnuelle(IEnumerable<Moyenne> moyennesDesPeriodes, RegleArrondi regle)
    {
        ArgumentNullException.ThrowIfNull(moyennesDesPeriodes);
        ArgumentNullException.ThrowIfNull(regle);
        var periodes = moyennesDesPeriodes.ToList();
        return periodes.Count == 0 ? null : Moyenne.Calculee(periodes.Average(m => m.Valeur), regle);
    }
}
