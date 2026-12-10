using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Caisse.Commands.CloturerCaisse;

/// <summary>Montant compté en XOF ; l'écart avec l'attendu est enregistré. Le caissier clôt sa session, l'intendant toute session.</summary>
[Autoriser(Roles.Caissier)]
public sealed record CloturerCaisseCommand(Guid SessionId, long MontantCompte) : ICommand<Result>;
