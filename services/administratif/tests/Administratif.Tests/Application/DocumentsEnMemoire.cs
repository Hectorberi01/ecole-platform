using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using BuildingBlocks.Testing;

namespace Administratif.Tests.Application;

public sealed class DocumentsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Document, DocumentId>(u), IDocumentRepository
{
    public Task<Document?> ParNumeroAsync(string numero, CancellationToken cancellationToken) => Task.FromResult(Ou(d => d.Numero.Valeur == numero).SingleOrDefault());

    public Task<Document?> ParJetonAsync(string jeton, CancellationToken cancellationToken) => Task.FromResult(Ou(d => d.Jeton.Correspond(jeton)).SingleOrDefault());
}
