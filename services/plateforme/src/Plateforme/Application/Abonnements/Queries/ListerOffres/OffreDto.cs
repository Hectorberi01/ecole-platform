namespace Plateforme.Application.Abonnements.Queries.ListerOffres;

public sealed record OffreDto(Guid Id, string Nom, long PrixParEleve, string Devise, int QuotaSmsMensuel, bool EstProposee);
