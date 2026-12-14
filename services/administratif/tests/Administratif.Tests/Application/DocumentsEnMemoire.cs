using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using BuildingBlocks.Testing;

namespace Administratif.Tests.Application;

public sealed class DocumentsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Document, DocumentId>(u), IDocumentRepository
{
    public Task<IReadOnlyList<Document>> DeLEleveAsync(Guid eleve, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Document>>(Ou(d => d.Eleve == eleve).OrderByDescending(d => d.DelivreLe).ToList());

    public Task<Document?> ParNumeroAsync(string numero, CancellationToken cancellationToken) => Task.FromResult(Ou(d => d.Numero.Valeur == numero).SingleOrDefault());

    public Task<Document?> ParJetonAsync(string jeton, CancellationToken cancellationToken) => Task.FromResult(Ou(d => d.Jeton.Correspond(jeton)).SingleOrDefault());

    public Task<IReadOnlyList<Document>> DeLEcoleAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Document>>(Tous.OrderByDescending(d => d.DelivreLe).ToList());
}
