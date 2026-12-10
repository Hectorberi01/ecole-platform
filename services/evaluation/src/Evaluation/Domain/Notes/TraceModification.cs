namespace Evaluation.Domain.Notes;

/// <summary>Trace d'une modification de note (EV-05) : qui, quand, ancienne et nouvelle valeur (nulle = absent).</summary>
public sealed record TraceModification(Guid Auteur, DateTimeOffset ModifieeLe, decimal? Ancienne, decimal? Nouvelle);
