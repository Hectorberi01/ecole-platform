using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Mobilite.Commands.AccepterTransfert;

/// <summary>Depuis l'école d'accueil, selon les places de la classe choisie.</summary>
[Autoriser(Roles.Secretaire, Roles.Directeur)]
public sealed record AccepterTransfertCommand(Guid DemandeTransfertId, Guid ClasseId) : ICommand<Result>;
