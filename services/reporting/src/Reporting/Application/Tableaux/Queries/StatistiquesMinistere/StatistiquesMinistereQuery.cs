using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Reporting.Application.Tableaux.Queries.StatistiquesMinistere;

/// <summary>Chiffres demandés par le ministère : effectifs et mouvements par classe, réussite, absentéisme.</summary>
[Autoriser(Roles.Directeur)]
public sealed record StatistiquesMinistereQuery : IQuery<Result<StatistiquesDto>>;
