using BuildingBlocks.Testing;
using Finance.Application.Abstractions;
using Finance.Domain.Facturation;

namespace Finance.Tests.Application.Fakes;

public sealed class EcheanciersEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Echeancier, EcheancierId>(u), IEcheancierRepository
{
    public Task<Echeancier?> DeLInscriptionAsync(Guid inscription, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(e => e.Inscription == inscription).SingleOrDefault());

    public Task<IReadOnlyList<Echeancier>> DeLEleveAsync(Guid eleve, CancellationToken cancellationToken) => Task.FromResult(Ou(e => e.Eleve == eleve));

    public Task<IReadOnlyList<Echeancier>> AvecEcheancesDepasseesAsync(DateOnly aujourdhui, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(e => e.Echeances.Any(x => x.Statut == StatutEcheance.AVenir && x.DateLimite < aujourdhui)));

    public Task<IReadOnlyList<Echeancier>> AvecRetardsAsync(CancellationToken cancellationToken) =>
        Task.FromResult(Ou(e => e.Echeances.Any(x => x.Statut == StatutEcheance.EnRetard)));
}
