using BuildingBlocks.Application.HorsLigne;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Persistence.Socle;

/// <summary>Journal des commandes hors ligne : écrit dans la transaction de la commande.</summary>
internal sealed class JournalCommandesHorsLigne<TDbContext>(TDbContext db, TimeProvider temps) : IJournalCommandesHorsLigne
    where TDbContext : DbContext
{
    public async Task<string?> ReponseAsync(Guid identifiantClient, CancellationToken cancellationToken) =>
        (await db.Set<CommandeHorsLigne>().FindAsync([identifiantClient], cancellationToken))?.Reponse;

    public void Enregistrer(Guid identifiantClient, string commande, string reponse) =>
        db.Set<CommandeHorsLigne>().Add(new CommandeHorsLigne(identifiantClient, commande, reponse, temps.GetUtcNow()));
}
