using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Concurrence;
using BuildingBlocks.Domain;
using BuildingBlocks.Messaging;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Persistence;

/// <summary>DbContext de base d'un service : unité de travail, filtre tenant global, tables outbox/inbox.</summary>
public abstract class EcoleDbContext(DbContextOptions options, ITenantContext tenantContext)
    : DbContext(options), IUnitOfWork, ITenantScopedDbContext
{
    public Guid? CurrentTenantId => tenantContext.TenantId;

    /// <summary>If-Match de la requête courante (posé par l'enregistrement du DbContext dans le conteneur).</summary>
    public VersionAttendue? VersionAttendue { get; set; }

    /// <summary>Tables et colonnes en snake_case, quel que soit l'appelant (service, migrations, tests).</summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        ArgumentNullException.ThrowIfNull(optionsBuilder);
        optionsBuilder.UseSnakeCaseNamingConvention();
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        ArgumentNullException.ThrowIfNull(configurationBuilder);
        Conventions.ConventionsEcole.Appliquer(configurationBuilder, GetType().Assembly);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        modelBuilder.ApplyMessagingTables();
        Socle.TablesSocle.Appliquer(modelBuilder);
        modelBuilder.ApplyTenantQueryFilters(this);
        Conventions.TenantPartout.AjouterAuxEnfants(modelBuilder, this);
        Conventions.ConventionsEcole.SuffixerIdentifiants(modelBuilder);

        // Jeton de concurrence des agrégats : colonne rowversion (8 octets, lue en ulong), exposée en ETag.
        foreach (var type in modelBuilder.Model.GetEntityTypes().Where(t => t.BaseType is null && !t.IsOwned() && typeof(IHasDomainEvents).IsAssignableFrom(t.ClrType)))
        {
            modelBuilder.Entity(type.ClrType).Property<ulong>(ConcurrenceInterceptor.Colonne)
                .HasColumnName(ConcurrenceInterceptor.NomColonne).IsRowVersion().HasConversion<byte[]>();
        }
    }

    /// <summary>SQL idempotent joué par le job de migration après les migrations (index sur expressions, droits...).</summary>
    public virtual IEnumerable<string> SqlApresMigration => [];

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        catch (DbUpdateConcurrencyException e)
        {
            throw new ConflitDeVersionException("La ressource a été modifiée par une autre requête.", e);
        }
    }
}
