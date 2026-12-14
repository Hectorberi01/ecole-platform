using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Mobilite.Commands.RefuserTransfert;

/// <summary>Depuis l'école d'accueil, avant acceptation ; le motif est visible du parent.</summary>
[Autoriser(Roles.Secretaire, Roles.Directeur)]
public sealed record RefuserTransfertCommand(Guid DemandeTransfertId, string Motif) : ICommand<Result>;
