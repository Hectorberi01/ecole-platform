using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Autorisations.Commands.AttribuerRolePoste;

/// <summary>Interne (PersonnelEmbauche) : rôle correspondant au poste RH. Idempotente.</summary>
[Autoriser(Systeme = true)]
[SansEcole]
public sealed record AttribuerRolePosteCommand(Guid EcoleId, Guid UtilisateurId, string TypePoste) : ICommand<Result>;
