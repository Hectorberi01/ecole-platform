using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.FacturationSaas.Commands.EnregistrerPaiementFactureSaas;

/// <summary>Paiement reçu (montant en XOF). Facture soldée : l'abonnement suspendu et l'école sont réactivés.</summary>
[Autoriser(Roles.AdminPlateforme)]
[SansEcole]
public sealed record EnregistrerPaiementFactureSaasCommand(Guid FactureId, long Montant) : ICommand<Result>;
