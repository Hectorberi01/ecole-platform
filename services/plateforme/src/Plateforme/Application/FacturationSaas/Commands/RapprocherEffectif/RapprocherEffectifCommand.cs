using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.FacturationSaas.Commands.RapprocherEffectif;

/// <summary>Interne (EffectifConstate, mensuel) : aligne l'effectif facturé sur l'instantané de Scolarité. Idempotente.</summary>
[Autoriser(Systeme = true)]
[SansEcole]
public sealed record RapprocherEffectifCommand(Guid EcoleId, Guid AnneeScolaireId, IReadOnlyList<Guid> Facturables, IReadOnlyList<Guid> Transferes) : ICommand<Result>;
