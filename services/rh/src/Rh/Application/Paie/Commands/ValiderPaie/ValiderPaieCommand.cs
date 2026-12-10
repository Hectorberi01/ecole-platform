using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Paie.Commands.ValiderPaie;

/// <summary>Paie figée : Finance enregistre la masse salariale en dépense.</summary>
[Autoriser(Roles.Directeur)]
public sealed record ValiderPaieCommand(int Annee, int Mois) : ICommand<Result>;
