using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Rh.Application.Echanges;

namespace Rh.Application.Contrats.Commands.SignerContrat;

/// <summary>Salaire mensuel (titulaire, CDD) ou taux horaire (vacataire), en XOF. Un seul contrat en cours par employé.</summary>
[Autoriser(Roles.Directeur)]
public sealed record SignerContratCommand(Guid EmployeId, TypeContratDto Type, DateOnly Debut, DateOnly? Fin, long? SalaireMensuel, long? TauxHoraire)
    : ICommand<Result<Guid>>;
