namespace VieScolaire.Application.CahierDeTextes.Queries.ListerCahier;

/// <summary>Consigne et Remise : premier devoir donné (nuls sans devoir).</summary>
public sealed record EntreeCahierDto(Guid Id, Guid ClasseId, string Matiere, DateOnly Date, Guid? SeanceId, string Contenu, string? Consigne, DateOnly? Remise);
