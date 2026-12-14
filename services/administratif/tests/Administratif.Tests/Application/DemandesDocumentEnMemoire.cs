using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using BuildingBlocks.Testing;

namespace Administratif.Tests.Application;

public sealed class DemandesDocumentEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<DemandeDocument, DemandeDocumentId>(u), IDemandeDocumentRepository
{
    public Task<IReadOnlyList<DemandeDocument>> DeLEleveAsync(Guid eleve, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<DemandeDocument>>(Ou(d => d.Eleve == eleve).OrderByDescending(d => d.DemandeeLe).ToList());

    public Task<IReadOnlyList<DemandeDocument>> DeLEcoleAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<DemandeDocument>>(Tous.OrderByDescending(d => d.DemandeeLe).ToList());
}
