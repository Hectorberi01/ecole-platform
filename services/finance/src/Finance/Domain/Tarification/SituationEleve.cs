namespace Finance.Domain.Tarification;

/// <summary>Ce qui ouvre droit à une réduction : rang dans la fratrie inscrite (1 = aîné), enfant du personnel, boursier.</summary>
public readonly record struct SituationEleve(int RangDansLaFratrie, bool EnfantDuPersonnel, bool Boursier, IReadOnlyCollection<TypeFrais> FraisFacultatifsChoisis);
