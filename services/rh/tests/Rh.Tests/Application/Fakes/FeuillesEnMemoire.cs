using BuildingBlocks.Testing;
using Rh.Application.Abstractions;
using Rh.Domain.Paie;
using Rh.Domain.Personnel;
using Rh.Domain.Temps;

namespace Rh.Tests.Application.Fakes;

public sealed class FeuillesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<FeuilleDHeures, FeuilleDHeuresId>(u), IFeuilleDHeuresRepository
{
    public Task<IReadOnlyList<FeuilleDHeures>> BrouillonsAsync(MoisPaie mois, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(f => f.Mois == mois && f.Statut == StatutFeuille.Brouillon));

    public Task<FeuilleDHeures?> PourAsync(EmployeId employe, MoisPaie mois, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(f => f.Employe == employe && f.Mois == mois).SingleOrDefault());
}
