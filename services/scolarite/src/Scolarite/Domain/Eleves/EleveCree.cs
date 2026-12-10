using BuildingBlocks.Domain;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Domain.Eleves;

public sealed record EleveCree(EleveId EleveId, Guid TenantId, IdentiteEleveId IdentiteEleveId, string Matricule, string Nom, string Prenoms, DateTimeOffset OccurredAt) : IDomainEvent;
