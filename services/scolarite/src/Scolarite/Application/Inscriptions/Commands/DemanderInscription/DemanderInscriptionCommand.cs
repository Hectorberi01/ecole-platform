using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Inscriptions.Commands.DemanderInscription;

/// <summary>Place réservée dans la classe ; Finance crée l'échéancier, l'inscription est validée au paiement des frais.</summary>
[Autoriser(Roles.Secretaire)]
public sealed record DemanderInscriptionCommand(Guid EleveId, Guid ClasseId) : ICommand<Result<Guid>>;
