using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Queries.VerifierDocument;

/// <summary>Lien du QR : authenticité, type, date ; aucune donnée personnelle.</summary>
[Public]
[SansEcole]
public sealed record VerifierDocumentQuery(string Jeton) : IQuery<Result<DocumentVerifieDto>>;
