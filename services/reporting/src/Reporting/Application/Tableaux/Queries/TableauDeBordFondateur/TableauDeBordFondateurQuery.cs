using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Reporting.Application.Tableaux.Queries.ComparerEcoles;

namespace Reporting.Application.Tableaux.Queries.TableauDeBordFondateur;

/// <summary>
/// Recouvrement, impayés, effectif, masse salariale, absentéisme et réussite, consolidés sur les écoles demandées
/// (par défaut l'école courante). Le fondateur peut viser plusieurs écoles de son groupe ; le directeur, la sienne seulement.
/// </summary>
[Autoriser(Roles.Fondateur, Roles.Directeur)]
public sealed record TableauDeBordFondateurQuery(IReadOnlyList<Guid>? EcoleIds = null) : IQuery<Result<GroupeDto>>;
