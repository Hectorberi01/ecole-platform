using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Paie.Commands.RetirerElementPaie;

/// <summary>Prime ou retenue retirée du bulletin du mois, tant que la paie n'est pas validée.</summary>
[Autoriser(Roles.Directeur, Roles.Comptable)]
public sealed record RetirerElementPaieCommand(int Annee, int Mois, Guid EmployeId, Guid ElementId) : ICommand<Result>;
