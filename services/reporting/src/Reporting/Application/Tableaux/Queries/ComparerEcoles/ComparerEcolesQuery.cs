using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Reporting.Application.Tableaux.Queries.ComparerEcoles;

/// <summary>Écoles du groupe de l'école courante : totaux consolidés et indicateurs par école.</summary>
[Autoriser(Roles.Fondateur)]
public sealed record ComparerEcolesQuery : IQuery<Result<GroupeDto>>;
