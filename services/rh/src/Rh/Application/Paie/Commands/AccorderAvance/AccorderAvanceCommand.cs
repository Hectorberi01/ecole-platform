using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Paie.Commands.AccorderAvance;

/// <summary>Avance sur salaire du mois (XOF), dans la limite du plafond ; retenue sur le bulletin.</summary>
[Autoriser(Roles.Directeur)]
public sealed record AccorderAvanceCommand(int Annee, int Mois, Guid EmployeId, long Montant, DateOnly Versee) : ICommand<Result>;
