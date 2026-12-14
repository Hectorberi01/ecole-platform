using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Eleves.Commands.DetacherTuteur;

/// <summary>Retire un tuteur de l'élève (rattachement erroné) : son compte parent ne suit plus l'élève (Identite). Contact principal : le premier tuteur restant le devient.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Secretaire)]
public sealed record DetacherTuteurCommand(Guid EleveId, Guid TuteurId) : ICommand<Result>;
