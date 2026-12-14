using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Paie.Commands.AjouterElementPaie;

/// <summary>Prime (Prime = true) ou retenue en XOF sur le bulletin du mois, tant que la paie n'est pas validée.</summary>
[Autoriser(Roles.Directeur, Roles.Comptable)]
public sealed record AjouterElementPaieCommand(int Annee, int Mois, Guid EmployeId, bool Prime, string Libelle, long Montant) : ICommand<Result>;
