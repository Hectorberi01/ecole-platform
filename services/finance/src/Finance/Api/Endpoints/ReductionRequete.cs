using Finance.Application.Echanges;

namespace Finance.Api.Endpoints;

/// <summary>Montant de la réduction en XOF.</summary>
public sealed record ReductionRequete(TypeFraisDto Type, long Montant, string Motif);
