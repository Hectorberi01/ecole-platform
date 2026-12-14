using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Comptes.Commands.DebloquerUtilisateur;

/// <summary>Débloque un utilisateur qui a un rôle dans l'école courante.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur)]
public sealed record DebloquerUtilisateurCommand(Guid UtilisateurId) : ICommand<Result>;
