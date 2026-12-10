using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Mobilite.Commands.AccueillirEleveTransfere;

/// <summary>
/// Interne (DossierTransfere, au nom de l'école d'accueil) : nouvel élève (même identité plateforme, état civil transmis,
/// nouveau matricule) et inscription par transfert dans la classe d'accueil. Ne touche que l'école d'accueil. Idempotente.
/// </summary>
[Autoriser(Systeme = true)]
public sealed record AccueillirEleveTransfereCommand(Guid DemandeTransfertId) : ICommand<Result>;
