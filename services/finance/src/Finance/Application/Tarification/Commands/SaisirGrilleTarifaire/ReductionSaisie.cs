using Finance.Application.Echanges;

namespace Finance.Application.Tarification.Commands.SaisirGrilleTarifaire;

/// <summary>Taux en pourcentage ; RangMinimal pour la fratrie (2 = à partir du deuxième enfant).</summary>
public sealed record ReductionSaisie(TypeReductionDto Type, decimal Taux, IReadOnlyList<TypeFraisDto> FraisConcernes, int RangMinimal = 1);
