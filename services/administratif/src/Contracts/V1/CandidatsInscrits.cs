namespace Administratif.Contracts.V1;

/// <summary>Topic examen : Type = Cep, Bepc ou Bac.</summary>
public sealed record CandidatsInscrits(Guid SessionExamenId, string Type, int Annee, int NombreCandidats);
