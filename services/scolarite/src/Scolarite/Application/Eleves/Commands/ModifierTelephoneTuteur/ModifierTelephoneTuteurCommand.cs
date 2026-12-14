using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Eleves.Commands.ModifierTelephoneTuteur;

/// <summary>Nouveau numéro du tuteur, pour tous ses enfants de l'école : le compte parent suit le numéro (Identite).</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Secretaire)]
public sealed record ModifierTelephoneTuteurCommand(Guid TuteurId, string Telephone) : ICommand<Result>;
