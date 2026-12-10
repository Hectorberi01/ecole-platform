namespace Reporting.Domain.Indicateurs;

/// <summary>Service de domaine (RE-02) : additionne les montants et effectifs ; les taux sont recalculés sur les totaux, jamais moyennés.</summary>
public static class ConsolidateurGroupe
{
    public static IndicateursGroupe Consolider(IReadOnlyCollection<IndicateursEcole> ecoles)
    {
        ArgumentNullException.ThrowIfNull(ecoles);
        if (ecoles.Select(e => e.Ecole).Distinct().Count() != ecoles.Count)
        {
            throw new ArgumentException("Une école apparaît deux fois.", nameof(ecoles));
        }

        var encaisse = CalculateurIndicateurs.Somme(ecoles.Select(e => e.Encaisse));
        var attendu = CalculateurIndicateurs.Somme(ecoles.Select(e => e.Attendu));
        var masse = CalculateurIndicateurs.Somme(ecoles.Select(e => e.MasseSalariale));
        return new IndicateursGroupe(
            encaisse,
            attendu,
            CalculateurIndicateurs.Taux(encaisse.Amount, attendu.Amount),
            CalculateurIndicateurs.Somme(ecoles.Select(e => e.Impayes)),
            ecoles.Sum(e => e.Effectif),
            masse,
            CalculateurIndicateurs.Taux(masse.Amount, encaisse.Amount),
            ecoles);
    }
}
