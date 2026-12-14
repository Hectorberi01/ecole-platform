using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Comptes.Commands.RetirerEnfantDuCompte;

/// <summary>Interne (TuteurDetache) : ce compte ne suit plus l'élève ; sans autre enfant dans l'école, son rôle parent passe en lecture seule.</summary>
[Autoriser(Systeme = true)]
[SansEcole]
public sealed record RetirerEnfantDuCompteCommand(Guid EcoleId, Guid EleveId, Guid UtilisateurId) : ICommand<Result>;
