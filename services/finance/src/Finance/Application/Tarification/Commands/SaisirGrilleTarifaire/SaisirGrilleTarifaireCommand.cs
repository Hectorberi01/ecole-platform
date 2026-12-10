using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Tarification.Commands.SaisirGrilleTarifaire;

/// <summary>Brouillon de la grille d'un niveau pour l'année : frais (XOF) et réductions, remplacés à chaque saisie.</summary>
[Autoriser(Roles.Comptable, Roles.Directeur)]
public sealed record SaisirGrilleTarifaireCommand(Guid AnneeScolaireId, string Niveau, IReadOnlyList<FraisSaisi> Frais, IReadOnlyList<ReductionSaisie> Reductions)
    : ICommand<Result<Guid>>;
