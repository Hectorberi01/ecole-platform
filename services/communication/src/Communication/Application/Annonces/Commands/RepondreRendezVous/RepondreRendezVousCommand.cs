using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Annonces.Commands.RepondreRendezVous;

/// <summary>Seul l'interlocuteur répond ; motif obligatoire pour un refus.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant)]
public sealed record RepondreRendezVousCommand(Guid RendezVousId, bool Accepte, string? Motif = null) : ICommand<Result>;
