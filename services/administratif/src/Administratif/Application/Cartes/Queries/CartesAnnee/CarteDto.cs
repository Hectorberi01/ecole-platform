namespace Administratif.Application.Cartes.Queries.CartesAnnee;

public sealed record CarteDto(Guid Id, Guid EleveId, int Edition, string Statut);
