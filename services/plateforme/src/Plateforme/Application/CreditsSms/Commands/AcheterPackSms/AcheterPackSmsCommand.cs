using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.CreditsSms.Commands.AcheterPackSms;

/// <summary>Pack payé par l'école (prix en XOF) : crédits ajoutés, Communication recharge son quota.</summary>
[Autoriser(Roles.Directeur)]
public sealed record AcheterPackSmsCommand(int Credits, long Prix) : ICommand<Result>;
