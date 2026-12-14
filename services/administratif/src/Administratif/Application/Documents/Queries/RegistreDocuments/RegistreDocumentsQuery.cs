using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Queries.RegistreDocuments;

/// <summary>Demandes et documents délivrés de toute l'école (secrétariat, direction).</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire)]
public sealed record RegistreDocumentsQuery : IQuery<Result<RegistreDocumentsDto>>;
