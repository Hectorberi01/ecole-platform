using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Tarification.Commands.PublierGrilleTarifaire;

/// <summary>Publie le brouillon de la grille du niveau pour l'année (saisi par SaisirGrilleTarifaire).</summary>
[Autoriser(Roles.Comptable, Roles.Directeur)]
public sealed record PublierGrilleTarifaireCommand(Guid AnneeScolaireId, string Niveau) : ICommand<Result<Guid>>;
