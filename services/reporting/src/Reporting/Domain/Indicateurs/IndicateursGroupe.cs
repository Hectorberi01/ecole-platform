using BuildingBlocks.Domain;

namespace Reporting.Domain.Indicateurs;

/// <summary>Indicateurs consolidés des écoles d'un groupe (RE-02), avec le détail par école.</summary>
public sealed record IndicateursGroupe(
    Money Encaisse,
    Money Attendu,
    decimal TauxRecouvrement,
    Money Impayes,
    int Effectif,
    Money MasseSalariale,
    decimal RatioMasseSalarialeRecettes,
    IReadOnlyCollection<IndicateursEcole> ParEcole);
