using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using BuildingBlocks.Persistence.Lecture;
using Microsoft.EntityFrameworkCore;

namespace Administratif.Infrastructure.Persistence.Repositories;

internal sealed class DocumentRepository(AdministratifDbContext db) : IDocumentRepository
{
    public void Add(Document document) => db.Set<Document>().Add(document);

    public Task<Document?> GetAsync(DocumentId id, CancellationToken cancellationToken) => db.Set<Document>().SingleOrDefaultAsync(d => d.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Document>> DeLEleveAsync(Guid eleve, CancellationToken cancellationToken) =>
        await db.Set<Document>().AsNoTracking().Where(d => d.Eleve == eleve).OrderByDescending(d => d.DelivreLe).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Document>> DeLEcoleAsync(CancellationToken cancellationToken) =>
        await db.Set<Document>().AsNoTracking().OrderByDescending(d => d.DelivreLe).ToListAsync(cancellationToken);

    public Task<Document?> ParNumeroAsync(string numero, CancellationToken cancellationToken) =>
        db.Set<Document>().SingleOrDefaultAsync(d => d.Numero == NumeroDocument.FromValue(numero), cancellationToken);

    /// <summary>Sans école courante : SESSION_CONTEXT(N'verification_document') ne rend visible que le document de ce jeton.</summary>
    public Task<Document?> ParJetonAsync(string jeton, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(jeton);
        var valeur = jeton.Trim().ToUpperInvariant();
        return db.AvecContexteAsync(
            AdministratifDbContext.CleVerificationDocument,
            valeur,
            () => db.Set<Document>().IgnoreQueryFilters().AsNoTracking().SingleOrDefaultAsync(d => d.Jeton == JetonVerification.FromValue(valeur), cancellationToken),
            cancellationToken);
    }
}
