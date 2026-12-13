using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Comptes.Commands.CreerCompteEleve;

/// <summary>Compte élève de l'école courante : téléphone de l'élève (connexion par OTP), rôle Eleve limité à sa classe. Renvoie l'utilisateur.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Secretaire)]
public sealed record CreerCompteEleveCommand(Guid EleveId, Guid ClasseId, string Nom, string Telephone) : ICommand<Result<Guid>>;
