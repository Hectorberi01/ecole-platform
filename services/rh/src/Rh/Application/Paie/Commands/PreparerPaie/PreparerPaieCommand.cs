using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Paie.Commands.PreparerPaie;

/// <summary>Bulletins du mois pour chaque employé actif sous contrat (heures validées pour les vacataires). Renvoie le nombre de bulletins.</summary>
[Autoriser(Roles.Comptable)]
public sealed record PreparerPaieCommand(int Annee, int Mois, decimal PlafondAvancePourcentage = 50) : ICommand<Result<int>>;
