using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.FacturationSaas.Commands.RetirerEleveFacture;

/// <summary>Interne (EleveTransfere) : l'élève quitte l'effectif de l'école d'origine ; l'école d'accueil le compte à son inscription.</summary>
[Autoriser(Systeme = true)]
[SansEcole]
public sealed record RetirerEleveFactureCommand(Guid EcoleId, Guid EleveId) : ICommand<Result>;
