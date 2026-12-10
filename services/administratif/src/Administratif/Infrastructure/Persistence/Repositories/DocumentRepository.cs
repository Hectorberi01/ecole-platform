using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using BuildingBlocks.Persistence.Lecture;
using Microsoft.EntityFrameworkCore;

namespace Administratif.Infrastructure.Persistence.Repositories;

internal sealed class DocumentRepository(AdministratifDbContext db) : IDocumentRepository
{
    public void Add(Document document) => db.Set<Document>().Add(document);

    public Task<Document?> GetAsync(DocumentId id, CancellationToken cancellationToken) => db.Set<Document>().SingleOrDefaultAsync(d => d.Id == id, cancellationToken);

    public Task<Document?> ParNumeroAsync(string numero, CancellationToken cancellationToken) =>
        db.Set<Document>().SingleOrDefaultAsync(d => d.Numero == NumeroDocument.FromValue(numero), cancellationToken);

    /// <summary>Sans école courante : app.verification_document ne rend visible que le document de ce jeton.</summary>
    public async Task<Document?> ParJetonAsync(string jeton, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(jeton);
        var valeur = jeton.Trim().ToUpperInvariant();
        var transactionPropre = db.Database.CurrentTransaction is null ? await db.Database.BeginTransactionAsync(cancellationToken) : null;
        try
        {
            await db.PremierAsync<string>("SELECT set_config('app.verification_document', @valeur, true)", new { valeur }, cancellationToken);
            var document = await db.Set<Document>().IgnoreQueryFilters().AsNoTracking()
                .SingleOrDefaultAsync(d => d.Jeton == JetonVerification.FromValue(valeur), cancellationToken);
            if (transactionPropre is not null)
            {
                await transactionPropre.CommitAsync(cancellationToken);
            }

            return document;
        }
        finally
        {
            if (transactionPropre is not null)
            {
                await transactionPropre.DisposeAsync();
            }
        }
    }
}
