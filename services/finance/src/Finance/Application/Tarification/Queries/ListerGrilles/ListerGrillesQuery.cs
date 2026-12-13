using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Tarification.Queries.ListerGrilles;

/// <summary>Grilles de l'année (toutes les années si nulle), brouillons compris.</summary>
[Autoriser(Roles.Comptable, Roles.Directeur, Roles.Fondateur, Roles.Caissier, Roles.Secretaire)]
public sealed record ListerGrillesQuery(Guid? AnneeScolaireId = null) : IQuery<Result<IReadOnlyList<GrilleDto>>>;
