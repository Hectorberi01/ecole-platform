using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Queries.DocumentsEleve;

/// <summary>Demandes et documents délivrés d'un élève, pour sa famille (parent : ses enfants seulement).</summary>
[Autoriser(Roles.Parent, Roles.ParentHistorique)]
public sealed record DocumentsEleveQuery(Guid EleveId) : IQuery<Result<DocumentsEleveDto>>, IConcerneEleve;
