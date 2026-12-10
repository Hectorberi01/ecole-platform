using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Preferences.Commands.DefinirQuotaInclus;

/// <summary>Interne (abonnement activé ou renouvelé) : quota SMS mensuel de l'offre, disponible dès ce mois. Rejouable sans cumul.</summary>
[Autoriser(Systeme = true)]
public sealed record DefinirQuotaInclusCommand(int QuotaMensuel, DateOnly Jour) : ICommand<Result>;
