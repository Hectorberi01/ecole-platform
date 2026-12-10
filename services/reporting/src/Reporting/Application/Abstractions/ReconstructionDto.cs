namespace Reporting.Application.Abstractions;

public sealed record ReconstructionDto(
    Guid Id, Guid? EcoleId, string Statut, DateTimeOffset DemandeeLe, DateTimeOffset? DebutLe, DateTimeOffset? FinLe,
    int Lus, int Traites, int Echecs, string? Erreur);
