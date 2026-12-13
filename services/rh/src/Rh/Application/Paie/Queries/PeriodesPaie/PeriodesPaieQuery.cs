using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Paie.Queries.PeriodesPaie;

/// <summary>Périodes de paie et leurs bulletins (montants déchiffrés), de la plus récente à la plus ancienne.</summary>
[Autoriser(Roles.Directeur, Roles.Fondateur, Roles.Comptable)]
public sealed record PeriodesPaieQuery : IQuery<Result<IReadOnlyList<PeriodePaieDto>>>;
