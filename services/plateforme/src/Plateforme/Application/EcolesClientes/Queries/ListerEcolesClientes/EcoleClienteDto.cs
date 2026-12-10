namespace Plateforme.Application.EcolesClientes.Queries.ListerEcolesClientes;

/// <summary>Offre : nom de l'offre de l'abonnement en cours. ElevesFactures : année scolaire la plus récente.</summary>
public sealed record EcoleClienteDto(Guid Id, string Nom, string Ville, string Pays, string Statut, DateOnly? FinEssai, string? Offre, int ElevesFactures);
