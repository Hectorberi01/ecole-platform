namespace VieScolaire.Application.CahierDeTextes.Queries.DevoirsAFaire;

public sealed record DevoirDto(Guid DevoirId, string Matiere, string Consigne, DateOnly Remise);
