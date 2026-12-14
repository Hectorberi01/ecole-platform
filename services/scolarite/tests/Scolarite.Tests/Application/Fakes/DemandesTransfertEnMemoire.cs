using BuildingBlocks.Testing;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Tests.Application.Fakes;

public sealed class DemandesTransfertEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<DemandeTransfert, DemandeTransfertId>(u), IDemandeTransfertRepository
{
    public Task<IReadOnlyList<DemandeTransfert>> DepartsDeLEleveAsync(EleveId eleve, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<DemandeTransfert>>(Ou(d => d.EleveOrigine == eleve).OrderByDescending(d => d.DemandeeLe).ToList());

    /// <summary>Le dépôt réel filtre sur l'école du jeton ; ici toutes les demandes, filtrées par le test.</summary>
    public Task<IReadOnlyList<DemandeTransfert>> DeLEcoleAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<DemandeTransfert>>(Tous.OrderByDescending(d => d.DemandeeLe).ToList());
}
