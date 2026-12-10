namespace Scolarite.Contracts.V1;

/// <summary>Topic classe : Niveau = nom du niveau (Sixieme, Terminale...), Serie pour le second cycle.</summary>
public sealed record ClasseCreee(Guid ClasseId, Guid AnneeScolaireId, string Niveau, string? Serie, string Nom, int Capacite);
