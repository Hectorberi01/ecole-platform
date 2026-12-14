using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Temps.Commands.SoumettreMaFeuille;

/// <summary>Le vacataire connecté soumet sa feuille d'heures du mois à la direction.</summary>
[Autoriser(Roles.Enseignant)]
public sealed record SoumettreMaFeuilleCommand(int Annee, int Mois) : ICommand<Result>;
