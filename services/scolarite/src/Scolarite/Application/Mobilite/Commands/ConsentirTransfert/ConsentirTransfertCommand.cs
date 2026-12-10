using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Mobilite.Commands.ConsentirTransfert;

/// <summary>Le parent autorise le partage du dossier en confirmant le code OTP reçu par SMS.</summary>
[Autoriser(Roles.Parent)]
public sealed record ConsentirTransfertCommand(Guid DemandeTransfertId, string Code) : ICommand<Result>;
