using BuildingBlocks.Persistence;
using BuildingBlocks.Persistence.Socle;
using BuildingBlocks.Tenancy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Adapters.Taches;

internal sealed class ExecuteurTaches<TDbContext>(RegistreTaches registre, IServiceScopeFactory scopes, ILogger<ExecuteurTaches<TDbContext>> logger) : IExecuteurTaches
    where TDbContext : EcoleDbContext
{
    public async Task<int> ExecuterAsync(string nom, DateTimeOffset instant, CancellationToken cancellationToken)
    {
        var tache = registre.Taches.FirstOrDefault(t => t.Nom == nom) ?? throw new InvalidOperationException($"Tâche inconnue : {nom}.");
        if (tache.Portee == PorteeTache.Systeme)
        {
            await using var scope = scopes.CreateAsyncScope();
            return await UneAsync(tache, scope.ServiceProvider, instant, null, cancellationToken) ? 0 : 1;
        }

        IReadOnlyList<Guid> ecoles;
        await using (var lecture = scopes.CreateAsyncScope())
        {
            ecoles = await lecture.ServiceProvider.GetRequiredService<TDbContext>().EcolesActivesAsync(cancellationToken);
        }

        // Une école en échec n'empêche pas les autres ; Quartz relancera au prochain déclenchement.
        var echecs = 0;
        foreach (var ecole in ecoles)
        {
            await using var scope = scopes.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<ITenantSetter>().SetTenant(ecole);
            if (!await UneAsync(tache, scope.ServiceProvider, instant, ecole, cancellationToken))
            {
                echecs++;
            }
        }

        return echecs;
    }

    private async Task<bool> UneAsync(DefinitionTache tache, IServiceProvider services, DateTimeOffset instant, Guid? ecole, CancellationToken cancellationToken)
    {
        try
        {
            var resultat = await tache.Executer(services, instant, cancellationToken);
            if (resultat.IsSuccess)
            {
                return true;
            }

            logger.LogWarning("Tâche {Tache} (école {Ecole}) refusée : {Code}", tache.Nom, ecole, resultat.Error.Code);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Tâche {Tache} (école {Ecole}) en erreur", tache.Nom, ecole);
        }

        return false;
    }
}
