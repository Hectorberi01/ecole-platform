using Finance.Application.Tarification.Commands.SaisirGrilleTarifaire;

namespace Finance.Api.Endpoints;

public sealed record GrilleRequete(IReadOnlyList<FraisSaisi> Frais, IReadOnlyList<ReductionSaisie>? Reductions = null);
