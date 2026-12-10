using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Encaissement.Commands.ConfirmerPaiementMobileMoney;

/// <summary>Webhook de la passerelle (signature vérifiée par l'Api). Rejoué, il ne s'applique qu'une fois.</summary>
[Public]
[SansEcole]
public sealed record ConfirmerPaiementMobileMoneyCommand(Guid PaiementId, bool Reussi, string? ReferenceOperateur, string? Raison = null) : ICommand<Result>;
