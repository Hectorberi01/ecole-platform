using BuildingBlocks.Domain;

namespace Finance.Domain.Tarification;

/// <summary>Service de domaine : frais nets d'un élève. Réductions NON cumulables : la plus forte s'applique à chaque frais.</summary>
public static class CalculateurReductions
{
    public static IReadOnlyList<FraisNet> Calculer(GrilleTarifaire grille, SituationEleve situation)
    {
        ArgumentNullException.ThrowIfNull(grille);
        ArgumentNullException.ThrowIfNull(situation.FraisFacultatifsChoisis);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(situation.RangDansLaFratrie);
        var applicables = grille.Reductions.Where(r => r.Type switch
        {
            TypeReduction.Fratrie => situation.RangDansLaFratrie >= r.RangMinimal,
            TypeReduction.EnfantDuPersonnel => situation.EnfantDuPersonnel,
            TypeReduction.Bourse => situation.Boursier,
            _ => false,
        }).ToList();

        return grille.Frais
            .Where(f => f.Obligatoire || situation.FraisFacultatifsChoisis.Contains(f.Type))
            .Select(f =>
            {
                var meilleure = applicables.Where(r => r.Concerne(f.Type)).MaxBy(r => r.Taux.Valeur);
                var remise = meilleure is null ? Money.Zero(f.Montant.Currency) : meilleure.Taux.Appliquer(f.Montant);
                return new FraisNet(f.Type, f.Libelle, f.Montant, f.Montant - remise, f.NombreEcheances, meilleure?.Type);
            })
            .ToList();
    }
}
