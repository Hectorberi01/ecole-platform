using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Eleves.Commands.DesignerContactPrincipal;

/// <summary>Le tuteur devient le contact principal de l'élève (un seul par élève).</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Secretaire)]
public sealed record DesignerContactPrincipalCommand(Guid EleveId, Guid TuteurId) : ICommand<Result>;
