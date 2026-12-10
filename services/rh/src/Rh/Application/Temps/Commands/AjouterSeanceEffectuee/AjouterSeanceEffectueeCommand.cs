using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Temps.Commands.AjouterSeanceEffectuee;

/// <summary>Interne (SeanceEffectuee) : ligne d'heures sur la feuille du mois de l'enseignant. Idempotente par séance.</summary>
[Autoriser(Systeme = true)]
public sealed record AjouterSeanceEffectueeCommand(Guid EmployeId, Guid SeanceId, DateOnly Date, Guid ClasseId, int Minutes) : ICommand<Result>;
