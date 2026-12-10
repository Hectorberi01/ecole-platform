using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Eleves.Commands.LierCompteTuteur;

/// <summary>Interne (CompteTuteurLie d'Identite).</summary>
[Autoriser(Systeme = true)]
public sealed record LierCompteTuteurCommand(Guid TuteurId, Guid UtilisateurId) : ICommand<Result>;
