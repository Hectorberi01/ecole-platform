using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Comptes.Commands.ReactiverCompte;

/// <summary>Le compte désactivé peut de nouveau se connecter.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur)]
public sealed record ReactiverCompteCommand(Guid UtilisateurId) : ICommand<Result>;
