using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Preferences.Commands.CrediterQuotaSms;

/// <summary>Interne (CreditsSmsAchetes, AbonnementActive) : segments ajoutés au quota de l'école.</summary>
[Autoriser(Systeme = true)]
public sealed record CrediterQuotaSmsCommand(int Segments) : ICommand<Result>;
