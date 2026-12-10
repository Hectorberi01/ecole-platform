using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.CreditsSms.Commands.DebiterSms;

/// <summary>Interne (NotificationEnvoyee, canal SMS) : débit idempotent par notification.</summary>
[Autoriser(Systeme = true)]
[SansEcole]
public sealed record DebiterSmsCommand(Guid EcoleId, Guid NotificationId, int Segments) : ICommand<Result>;
