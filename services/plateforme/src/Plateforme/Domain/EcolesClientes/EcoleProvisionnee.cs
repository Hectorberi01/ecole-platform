using BuildingBlocks.Domain;

namespace Plateforme.Domain.EcolesClientes;

public sealed record EcoleProvisionnee(EcoleId EcoleId, string Nom, string Ville, string Pays, DateTimeOffset OccurredAt, Guid? GroupeScolaire = null) : IDomainEvent;
