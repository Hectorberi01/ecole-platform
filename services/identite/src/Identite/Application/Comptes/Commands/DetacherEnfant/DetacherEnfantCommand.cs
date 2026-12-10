using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Comptes.Commands.DetacherEnfant;

/// <summary>Interne (EleveTransfere) : les parents de l'élève à l'école d'origine passent en lecture seule s'il n'y reste aucun enfant.</summary>
[Autoriser(Systeme = true)]
[SansEcole]
public sealed record DetacherEnfantCommand(Guid EcoleId, Guid EleveId) : ICommand<Result>;
