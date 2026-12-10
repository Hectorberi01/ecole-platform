using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Temps.Commands.CloturerFeuillesDHeures;

/// <summary>Tâche de fin de mois par école : les feuilles d'heures encore en brouillon sont soumises à validation. Renvoie le nombre.</summary>
[Autoriser(Systeme = true)]
public sealed record CloturerFeuillesDHeuresCommand(int Annee, int Mois) : ICommand<Result<int>>;
