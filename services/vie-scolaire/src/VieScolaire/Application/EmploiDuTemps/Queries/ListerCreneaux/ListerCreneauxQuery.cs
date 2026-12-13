using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.EmploiDuTemps.Queries.ListerCreneaux;

/// <summary>Créneaux de la semaine type de chaque classe (dernier emploi du temps de la classe).</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Surveillant, Roles.Enseignant, Roles.Secretaire)]
public sealed record ListerCreneauxQuery : IQuery<Result<IReadOnlyList<CreneauClasseDto>>>;
