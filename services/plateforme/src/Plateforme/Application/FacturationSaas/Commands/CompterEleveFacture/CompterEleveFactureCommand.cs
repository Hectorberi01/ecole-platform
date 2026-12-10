using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.FacturationSaas.Commands.CompterEleveFacture;

/// <summary>Interne (EleveInscrit) : l'élève compte dans l'effectif facturé de l'année. Idempotente.</summary>
[Autoriser(Systeme = true)]
[SansEcole]
public sealed record CompterEleveFactureCommand(Guid EcoleId, Guid AnneeScolaireId, Guid EleveId) : ICommand<Result>;
