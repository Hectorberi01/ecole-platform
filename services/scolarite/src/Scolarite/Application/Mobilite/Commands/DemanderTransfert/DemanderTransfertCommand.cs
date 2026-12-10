using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Mobilite.Commands.DemanderTransfert;

/// <summary>Depuis l'école d'origine : le parent (ou le secrétariat) choisit l'école d'accueil. Même groupe : consentement automatique.</summary>
[Autoriser(Roles.Parent)]
public sealed record DemanderTransfertCommand(Guid EleveId, Guid EcoleAccueilId) : ICommand<Result<Guid>>, IConcerneEleve;
