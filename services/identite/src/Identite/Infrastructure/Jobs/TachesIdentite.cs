using BuildingBlocks.Adapters.Taches;
using Microsoft.EntityFrameworkCore;
using Identite.Domain.Sessions;
using Identite.Infrastructure.Adapters.Redis;
using Identite.Infrastructure.Persistence;

namespace Identite.Infrastructure.Jobs;

/// <summary>Tâches planifiées du service (Quartz en cluster, heure du Bénin). Taches:Actives=false les désactive.</summary>
internal static class TachesIdentite
{
    public static IServiceCollection AddTachesIdentite(this IServiceCollection services, IConfiguration configuration) =>
        services.AddEcoleTaches<IdentiteDbContext>(configuration, "identite", DependencyInjection.DatabaseConnectionName, t => t
            // Purge horaire : demandes d'OTP expirées depuis un jour, sessions expirées depuis 30 jours.
            .Systeme("purger-otp-et-sessions", "0 5 * * * ?", async (services, instant, ct) =>
            {
                var db = services.GetRequiredService<IdentiteDbContext>();
                await db.Set<DemandeOtp>().Where(d => d.ExpireLe < instant.AddDays(-1)).ExecuteDeleteAsync(ct);
                await db.Set<Session>().Where(s => s.ExpireLe < instant.AddDays(-30)).ExecuteDeleteAsync(ct);
            })
            // Écoles suspendues vues par la gateway : resynchronisées depuis la base.
            .Systeme("synchroniser-ecoles-suspendues", "0 */5 * * * ?", (services, _, ct) => RegistreEcolesSuspendues.SynchroniserAsync(services, ct)));
}
