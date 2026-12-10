using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Sessions.Commands.ConfirmerOtp;

/// <summary>
/// Utilisateur connecté : confirme une opération sensible d'un autre service (consentement de transfert...) avec le code
/// reçu sur son téléphone. Le service appelant relaie le jeton de l'utilisateur.
/// </summary>
[Autoriser]
[SansEcole]
public sealed record ConfirmerOtpCommand(string Code) : ICommand<Result>;
