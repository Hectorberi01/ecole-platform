using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.FacturationSaas.Commands.EmettreFacturesSaas;

/// <summary>Tâche planifiée : facture annuelle de chaque abonnement pas encore facturé, sur l'effectif inscrit à cette date. Renvoie le nombre de factures.</summary>
[Autoriser(Roles.AdminPlateforme, Systeme = true)]
[SansEcole]
public sealed record EmettreFacturesSaasCommand(DateOnly Date, int DelaiPaiementJours = 30) : ICommand<Result<int>>;
