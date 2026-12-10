using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Autorisations.Commands.RetirerRolesPoste;

/// <summary>
/// Interne (RH : départ du personnel) : retire dans l'école les rôles issus d'un poste (enseignant, direction, comptabilité...).
/// Les autres rôles (fondateur, parent) restent. Le prochain rafraîchissement de jeton n'a plus accès à l'école. Idempotente.
/// </summary>
[Autoriser(Systeme = true)]
[SansEcole]
public sealed record RetirerRolesPosteCommand(Guid EcoleId, Guid UtilisateurId) : ICommand<Result<int>>;
