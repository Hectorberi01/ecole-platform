using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Bulletins.Queries.AppreciationsClasse;

/// <summary>Appréciations saisies sur les bulletins de la classe pour la période (codes matière).</summary>
[Autoriser(Roles.Enseignant, Roles.Censeur, Roles.Directeur, Roles.Fondateur)]
public sealed record AppreciationsClasseQuery(Guid ClasseId, Guid PeriodeId) : IQuery<Result<IReadOnlyList<AppreciationsEleveDto>>>;
