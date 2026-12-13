using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Personnel.Queries.DossiersPersonnel;

/// <summary>Personnel actif et sorti, avec ses postes et ses contrats (montants déchiffrés).</summary>
[Autoriser(Roles.Directeur, Roles.Fondateur, Roles.Comptable)]
public sealed record DossiersPersonnelQuery : IQuery<Result<IReadOnlyList<DossierEmployeDto>>>;
