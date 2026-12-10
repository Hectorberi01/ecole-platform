using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Concurrence;
using BuildingBlocks.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BuildingBlocks.Persistence;

public static class DependencyInjection
{
    /// <summary>DbContext PostgreSQL du service avec intercepteurs (tenant RLS, garde tenant, événements de domaine) et health check.</summary>
    public static IServiceCollection AddEcoleDbContext<TDbContext>(this IServiceCollection services, string connectionName)
        where TDbContext : EcoleDbContext
    {
        services.AddScoped<ConcurrenceInterceptor>();
        services.AddScoped<DomainEventsInterceptor>();
        services.AddDbContext<TDbContext>((sp, options) => options
            .UseNpgsql(ConnectionString(sp.GetRequiredService<IConfiguration>(), connectionName), npgsql => npgsql.MigrationsHistoryTable("__ef_migrations_history"))
            .AddInterceptors(
                sp.GetRequiredService<TenantConnectionInterceptor>(),
                sp.GetRequiredService<TenantGuardInterceptor>(),
                sp.GetRequiredService<ConcurrenceInterceptor>(),
                VersionAuChargementInterceptor.Instance,
                sp.GetRequiredService<DomainEventsInterceptor>()));

        services.Replace(ServiceDescriptor.Scoped(sp =>
        {
            var db = ActivatorUtilities.CreateInstance<TDbContext>(sp);
            db.VersionAttendue = sp.GetService<VersionAttendue>();
            return db;
        }));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<TDbContext>());
        services.AddScoped<ITransactionCommande, TransactionCommande<TDbContext>>();
        services.TryAddScoped<BuildingBlocks.Application.HorsLigne.IJournalCommandesHorsLigne, Socle.JournalCommandesHorsLigne<TDbContext>>();
        services.TryAddSingleton(TimeProvider.System);
        services.AddHealthChecks().AddDbContextCheck<TDbContext>(name: "database", tags: ["ready"]);
        return services;
    }

    private static string ConnectionString(IConfiguration configuration, string connectionName) =>
        configuration.GetConnectionString(connectionName)
            ?? throw new InvalidOperationException($"ConnectionStrings:{connectionName} est obligatoire.");

    /// <summary>
    /// Job de migration : lancé avec --migrer, le service applique ses migrations puis s'arrête (true).
    /// Les migrations ne sont jamais appliquées au démarrage normal. Le job utilise le rôle propriétaire du schéma
    /// (chaîne de connexion fournie au job), le service le rôle applicatif sans BYPASSRLS.
    /// </summary>
    public static async Task<bool> MigrerSiDemandeAsync<TDbContext>(this WebApplication app, string[] args)
        where TDbContext : DbContext
    {
        ArgumentNullException.ThrowIfNull(app);
        ArgumentNullException.ThrowIfNull(args);
        if (!args.Contains(ArgumentMigration, StringComparer.Ordinal))
        {
            return false;
        }

        await app.Services.MigrerAsync<TDbContext>();
        return true;
    }

    public const string ArgumentMigration = "--migrer";

    public static async Task MigrerAsync<TDbContext>(this IServiceProvider services)
        where TDbContext : DbContext
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<TDbContext>();
        await db.Database.MigrateAsync();

        // Schémas hors public (ex. ecole, global) : droits du rôle applicatif, absents des privilèges par défaut.
        foreach (var schema in db.Model.GetEntityTypes().Select(t => t.GetSchema()).OfType<string>().Where(s => s != "public").Distinct(StringComparer.Ordinal))
        {
            await db.Database.ExecuteSqlRawAsync(MigrationBuilderExtensions.SqlAccesSchema(schema));
        }

        // RLS sur toutes les tables à tenant_id (idempotent) : aucune table oubliée dans une migration.
        foreach (var table in Conventions.TenantPartout.TablesAvecTenant(db.Model))
        {
            await db.Database.ExecuteSqlRawAsync(RowLevelSecurity.EnableSql(table));
        }

        // Tables en ajout seul : ni UPDATE ni DELETE pour le rôle applicatif.
        foreach (var table in db.Model.GetEntityTypes().Where(Conventions.TenantPartout.EstAjoutSeul)
                     .Select(t => t.GetSchema() is { } schema ? $"{schema}.{t.GetTableName()}" : t.GetTableName()!).Distinct(StringComparer.Ordinal))
        {
            await db.Database.ExecuteSqlRawAsync(MigrationBuilderExtensions.SqlAjoutSeul(table));
        }

        foreach (var sql in Socle.TablesSocle.SqlEcolesActives)
        {
            await db.Database.ExecuteSqlRawAsync(sql);
        }

        if (db is EcoleDbContext ecole)
        {
            foreach (var sql in ecole.SqlApresMigration)
            {
                await db.Database.ExecuteSqlRawAsync(sql);
            }
        }

        // Étapes hors EF (tables de Quartz...), sur la même connexion propriétaire.
        var connexion = db.Database.GetConnectionString()!;
        foreach (var etape in scope.ServiceProvider.GetServices<Socle.IEtapeMigration>())
        {
            await etape.ExecuterAsync(connexion, CancellationToken.None);
        }
    }
}
