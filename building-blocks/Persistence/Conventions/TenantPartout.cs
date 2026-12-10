using System.Linq.Expressions;
using BuildingBlocks.Domain;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BuildingBlocks.Persistence.Conventions;

/// <summary>
/// tenant_id sur chaque table : les entités enfants (collections des agrégats) reçoivent une colonne cachée,
/// remplie à l'insertion (TenantGuardInterceptor), filtrée comme les racines et couverte par la RLS.
/// </summary>
public static class TenantPartout
{
    public const string Propriete = "TenantId";
    private const string AnnotationSansTenant = "Ecole:SansTenant";
    private const string AnnotationAjoutSeul = "Ecole:AjoutSeul";

    /// <summary>Table hors école (référentiel global, mobilité, plateforme) : ni tenant_id caché, ni RLS.</summary>
    public static EntityTypeBuilder<T> SansTenant<T>(this EntityTypeBuilder<T> builder)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.HasAnnotation(AnnotationSansTenant, true);
        return builder;
    }

    /// <summary>Agrégat en ajout seul : jamais réécrit (pas de mise à jour forcée pour la concurrence).</summary>
    public static EntityTypeBuilder<T> AjoutSeul<T>(this EntityTypeBuilder<T> builder)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.HasAnnotation(AnnotationAjoutSeul, true);
        return builder;
    }

    /// <summary>Collection possédée en ajout seul (journal) : ses lignes ne sont jamais réécrites.</summary>
    public static OwnedNavigationBuilder<TProprietaire, TPossede> AjoutSeul<TProprietaire, TPossede>(this OwnedNavigationBuilder<TProprietaire, TPossede> builder)
        where TProprietaire : class
        where TPossede : class
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.HasAnnotation(AnnotationAjoutSeul, true);
        return builder;
    }

    public static bool EstSansTenant(this IReadOnlyEntityType type) => type.FindAnnotation(AnnotationSansTenant)?.Value is true;

    public static bool EstAjoutSeul(this IReadOnlyEntityType type) => type.FindAnnotation(AnnotationAjoutSeul)?.Value is true;

    internal static void AjouterAuxEnfants(ModelBuilder modelBuilder, ITenantScopedDbContext context)
    {
        var tenantCourant = Expression.Property(Expression.Constant(context, context.GetType()), nameof(ITenantScopedDbContext.CurrentTenantId));
        // Seulement les entités configurées : un type découvert provisoirement (value object) ne doit pas être figé en entité.
        foreach (var type in modelBuilder.Model.GetEntityTypes().Where(t => ((IConventionEntityType)t).GetConfigurationSource() == ConfigurationSource.Explicit && t.FindPrimaryKey() is not null).ToList())
        {
            if (type.IsOwned())
            {
                AjouterAuPossede(type);
                continue;
            }

            if (type.BaseType is not null || type.IsKeyless || type.EstSansTenant() || typeof(ITenantOwned).IsAssignableFrom(type.ClrType)
                || type.FindProperty(Propriete) is not null || type.HasSharedClrType)
            {
                continue;
            }

            var entite = modelBuilder.Entity(type.ClrType);
            entite.Property<Guid>(Propriete).HasColumnName(TenantQueryFilter.TenantIdColumn);
            entite.HasIndex(Propriete);
            var e = Expression.Parameter(type.ClrType, "e");
            var valeur = Expression.Convert(
                Expression.Call(typeof(EF), nameof(EF.Property), [typeof(Guid)], e, Expression.Constant(Propriete)),
                typeof(Guid?));
            entite.HasQueryFilter(Expression.Lambda(Expression.Equal(valeur, tenantCourant), e));
        }
    }

    /// <summary>Collection possédée dans sa propre table : colonne cachée sans filtre (le filtre du propriétaire s'applique).</summary>
    private static void AjouterAuPossede(IMutableEntityType type)
    {
        var proprietaire = type.FindOwnership()?.PrincipalEntityType;
        var table = type.GetTableName();
        if (proprietaire is null || table is null || table == proprietaire.GetTableName() || proprietaire.EstSansTenant() || type.FindProperty(Propriete) is not null
            || (!typeof(ITenantOwned).IsAssignableFrom(proprietaire.ClrType) && proprietaire.FindProperty(Propriete) is null))
        {
            return;
        }

        var tenant = type.AddProperty(Propriete, typeof(Guid));
        tenant.SetColumnName(TenantQueryFilter.TenantIdColumn);
        type.AddIndex(tenant);
    }

    /// <summary>Tables couvertes par la RLS : celles qui ont une colonne tenant_id.</summary>
    public static IEnumerable<string> TablesAvecTenant(IModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        return model.GetEntityTypes()
            .Where(t => !t.EstSansTenant() && t.GetTableName() is not null && t.GetProperties().Any(p => p.GetColumnName() == TenantQueryFilter.TenantIdColumn))
            .Select(t => t.GetSchema() is { } schema ? $"{schema}.{t.GetTableName()}" : t.GetTableName()!)
            .Distinct(StringComparer.Ordinal);
    }
}
