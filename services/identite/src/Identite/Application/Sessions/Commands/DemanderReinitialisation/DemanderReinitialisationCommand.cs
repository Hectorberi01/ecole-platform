using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Sessions.Commands.DemanderReinitialisation;

/// <summary>Mot de passe oublié : un code est envoyé à l'adresse du compte. La réponse ne dit pas si l'adresse a un compte.</summary>
[Public]
[SansEcole]
public sealed record DemanderReinitialisationCommand(string Email) : ICommand<Result<ReinitialisationDemandee>>;
