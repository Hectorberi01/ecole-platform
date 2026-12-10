using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Bulletins.Commands.ImporterBulletinsRecus;

/// <summary>Interne (élève accueilli par transfert) : ses bulletins publiés à l'origine deviennent des bulletins reçus. Touche les deux écoles.</summary>
[Autoriser(Systeme = true)]
[SansEcole]
public sealed record ImporterBulletinsRecusCommand(Guid DemandeTransfertId, Guid EcoleAccueilId, Guid EleveAccueilId) : ICommand<Result<int>>;
