using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Caisse.Commands.OuvrirCaisse;

/// <summary>Session du caissier connecté sur un poste (ex. C1), avec son fond de caisse en XOF.</summary>
[Autoriser(Roles.Caissier)]
public sealed record OuvrirCaisseCommand(string Poste, long FondInitial) : ICommand<Result<Guid>>;
