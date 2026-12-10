using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Ecoles.Commands.CreerEcole;

/// <summary>École provisionnée par Plateforme : même identifiant partout. Idempotente.</summary>
[Autoriser(Roles.AdminPlateforme, Systeme = true)]
[SansEcole]
public sealed record CreerEcoleCommand(Guid EcoleId, string Nom, Guid? GroupeScolaireId = null) : ICommand<Result>;
