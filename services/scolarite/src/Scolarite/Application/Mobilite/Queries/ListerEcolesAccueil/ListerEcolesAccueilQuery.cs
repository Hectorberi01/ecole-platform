using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Mobilite.Queries.ListerEcolesAccueil;

/// <summary>Annuaire des autres écoles : choix du parent, noms affichés au secrétariat.</summary>
[Autoriser(Roles.Parent, Roles.Fondateur, Roles.Directeur, Roles.Secretaire)]
public sealed record ListerEcolesAccueilQuery : IQuery<Result<IReadOnlyList<EcoleAccueilDto>>>;
