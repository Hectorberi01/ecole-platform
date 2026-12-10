using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Facturation.Commands.CreerEcheancier;

/// <summary>Interne (InscriptionDemandee) : frais nets de la grille du niveau, réductions automatiques comprises. Idempotente.</summary>
[Autoriser(Systeme = true)]
public sealed record CreerEcheancierCommand(Guid InscriptionId, Guid EleveId, Guid ClasseId, Guid AnneeScolaireId) : ICommand<Result>;
