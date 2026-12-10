using BuildingBlocks.Domain;

namespace Reporting.Domain.Indicateurs;

/// <summary>Tableau de bord du fondateur pour une école (RE-01). Taux en pourcentage à une décimale.</summary>
public sealed record IndicateursEcole(
    Guid Ecole,
    Money Encaisse,
    Money Attendu,
    decimal TauxRecouvrement,
    Money Impayes,
    IReadOnlyDictionary<Guid, Money> ImpayesParClasse,
    int Effectif,
    Money MasseSalariale,
    decimal RatioMasseSalarialeRecettes,
    decimal TauxAbsenteisme,
    decimal TauxReussite);
