using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Comptes.Commands.DesactiverCompte;

/// <summary>La personne ne peut plus se connecter ; ses sessions sont fermées, ses rôles et son historique conservés.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur)]
public sealed record DesactiverCompteCommand(Guid UtilisateurId) : ICommand<Result>;
