using BuildingBlocks.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Persistence;

/// <summary>Transaction EF autour d'une commande ; réutilise celle déjà ouverte (traitement d'inbox).</summary>
internal sealed class TransactionCommande<TDbContext>(TDbContext db) : ITransactionCommande
    where TDbContext : DbContext
{
    public async Task ExecuterAsync(Func<Task> action, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(action);
        if (db.Database.CurrentTransaction is not null)
        {
            await action();
            return;
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await action();
        await transaction.CommitAsync(cancellationToken);
    }
}
