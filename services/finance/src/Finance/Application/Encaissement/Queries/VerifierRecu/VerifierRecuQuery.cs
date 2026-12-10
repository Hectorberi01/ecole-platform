using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Encaissement.Queries.VerifierRecu;

/// <summary>Lien du QR imprimé sur le reçu : vérification publique, sans donnée personnelle.</summary>
[Public]
[SansEcole]
public sealed record VerifierRecuQuery(string Jeton) : IQuery<Result<RecuVerifieDto>>;
