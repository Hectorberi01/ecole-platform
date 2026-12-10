using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Facturation.Commands.AnnulerEcheancesFutures;

/// <summary>Interne (EleveTransfere) : à l'école d'origine, les échéances après le départ sont annulées, le dû avant reste exigible.</summary>
[Autoriser(Systeme = true)]
[SansEcole]
public sealed record AnnulerEcheancesFuturesCommand(Guid EleveId, DateOnly Depart) : ICommand<Result>;
