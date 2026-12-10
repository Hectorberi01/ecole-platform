using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Mobilite.Commands.DiffererLiberation;

/// <summary>Motif visible du parent (ex. livres non rendus). Jamais pour un impayé.</summary>
[Autoriser(Roles.Directeur)]
public sealed record DiffererLiberationCommand(Guid DemandeTransfertId, string Motif) : ICommand<Result>;
