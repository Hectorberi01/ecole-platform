using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Identite.Application.Echanges;

namespace Identite.Application.Comptes.Commands.CreerComptePersonnel;

/// <summary>
/// Compte du personnel (e-mail + mot de passe initial) avec son rôle dans une école. Renvoie l'utilisateur.
/// Fondateur ou directeur : école courante. Administrateur plateforme : EcoleId obligatoire (premier fondateur).
/// E-mail déjà connu : le rôle est ajouté au compte existant, son mot de passe ne change pas.
/// </summary>
[Autoriser(Roles.AdminPlateforme, Roles.Fondateur, Roles.Directeur)]
[SansEcole]
public sealed record CreerComptePersonnelCommand(
    string Nom,
    string Email,
    string MotDePasseInitial,
    RoleUtilisateurDto Role,
    string? Telephone = null,
    Guid? ClasseId = null,
    Guid? EcoleId = null) : ICommand<Result<Guid>>;
