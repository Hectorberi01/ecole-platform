using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Comptes.Commands.ReinitialiserMotDePasse;

/// <summary>Nouveau mot de passe provisoire, renvoyé une seule fois ; les sessions ouvertes sont fermées.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur)]
public sealed record ReinitialiserMotDePasseCommand(Guid UtilisateurId) : ICommand<Result<string>>;
