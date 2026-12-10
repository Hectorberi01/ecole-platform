using System.Linq.Expressions;
using System.Reflection;
using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BuildingBlocks.Persistence.Conventions;

/// <summary>Conventions communes : identifiants typés en uuid, énumérations en texte, Money en deux colonnes (montant bigint, devise char(3)).</summary>
public static class ConventionsEcole
{
    public static void Appliquer(ModelConfigurationBuilder configuration, params Assembly[] domaines)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        configuration.Properties<Enum>().HaveConversion<string>().HaveMaxLength(60);
        foreach (var type in domaines.Append(typeof(EcoleId).Assembly).Distinct().SelectMany(IdentifiantsTypes))
        {
            configuration.Properties(type).HaveConversion(typeof(ConvertisseurIdentifiant<>).MakeGenericType(type));
        }
    }

    /// <summary>Colonne d'un identifiant typé nommée {propriete}_id (Utilisateur -> utilisateur_id), sauf nom explicite.</summary>
    internal static void SuffixerIdentifiants(ModelBuilder modelBuilder)
    {
        foreach (var type in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var propriete in type.GetProperties().Cast<IMutableProperty>().Concat(type.GetComplexProperties().SelectMany(c => c.ComplexType.GetProperties())))
            {
                var clr = Nullable.GetUnderlyingType(propriete.ClrType) ?? propriete.ClrType;
                // Nom par défaut seulement : un nom explicite (déjà en _id ou différent) est conservé.
                var colonne = propriete.GetColumnName();
                if (propriete.Name is "Id" || propriete.Name.EndsWith("Id", StringComparison.Ordinal) || propriete.IsShadowProperty()
                    || colonne.EndsWith("_id", StringComparison.Ordinal) || !colonne.EndsWith(Snake(propriete.Name), StringComparison.Ordinal)
                    || !(clr.Name.EndsWith("Id", StringComparison.Ordinal) && clr.IsValueType && clr.GetProperty("Value")?.PropertyType == typeof(Guid)))
                {
                    continue;
                }

                propriete.SetColumnName($"{colonne}_id");
            }
        }
    }

    public static string Snake(string nom)
    {
        ArgumentNullException.ThrowIfNull(nom);
        var sb = new System.Text.StringBuilder();
        for (var i = 0; i < nom.Length; i++)
        {
            if (char.IsUpper(nom[i]) && i > 0 && (char.IsLower(nom[i - 1]) || (i + 1 < nom.Length && char.IsLower(nom[i + 1]))))
            {
                sb.Append('_');
            }

            sb.Append(char.ToLowerInvariant(nom[i]));
        }

        return sb.ToString();
    }

    /// <summary>Types valeur XxxId(Guid Value) : convertis en uuid.</summary>
    public static IEnumerable<Type> IdentifiantsTypes(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        return assembly.GetTypes().Where(t =>
            t is { IsValueType: true, IsEnum: false, IsGenericType: false }
            && t.Name.EndsWith("Id", StringComparison.Ordinal)
            && t.GetProperty("Value")?.PropertyType == typeof(Guid)
            && t.GetConstructor([typeof(Guid)]) is not null);
    }

    /// <summary>Money : colonne {nom} (bigint) et {nom}_devise (char(3)).</summary>
    public static ComplexPropertyBuilder<Money> Argent<TEntite>(this EntityTypeBuilder<TEntite> entite, Expression<Func<TEntite, Money>> propriete, string nom)
        where TEntite : class
    {
        ArgumentNullException.ThrowIfNull(entite);
        var argent = entite.ComplexProperty(propriete);
        argent.Property(m => m.Amount).HasColumnName(nom);
        argent.Property(m => m.Currency).HasColumnName($"{nom}_devise").HasColumnType("character(3)");
        return argent;
    }

    /// <summary>Money facultatif.</summary>
    public static ComplexPropertyBuilder<Money> Argent<TEntite>(this EntityTypeBuilder<TEntite> entite, Expression<Func<TEntite, Money?>> propriete, string nom)
        where TEntite : class
    {
        ArgumentNullException.ThrowIfNull(entite);
        var argent = entite.ComplexProperty(propriete);
        argent.Property(m => m.Amount).HasColumnName(nom);
        argent.Property(m => m.Currency).HasColumnName($"{nom}_devise").HasColumnType("character(3)");
        return argent;
    }

    /// <summary>
    /// Value object à une seule valeur (Email, Telephone, NomEcole...) : colonne de cette valeur, relue par le constructeur privé
    /// (sans revalidation : la base ne contient que des valeurs déjà validées).
    /// </summary>
    public static PropertyBuilder<TValeur> EnValeur<TValeur>(this PropertyBuilder<TValeur> propriete, int? longueur = null)
        where TValeur : class?
    {
        ArgumentNullException.ThrowIfNull(propriete);
        propriete.HasConversion(ConvertisseurPour(typeof(TValeur)));
        if (longueur is { } max)
        {
            propriete.HasMaxLength(max);
        }

        return propriete;
    }

    /// <summary>Même chose pour une propriété d'un type complexe.</summary>
    public static ComplexTypePropertyBuilder<TValeur> EnValeur<TValeur>(this ComplexTypePropertyBuilder<TValeur> propriete, int? longueur = null)
        where TValeur : class?
    {
        ArgumentNullException.ThrowIfNull(propriete);
        propriete.HasConversion(ConvertisseurPour(typeof(TValeur)));
        if (longueur is { } max)
        {
            propriete.HasMaxLength(max);
        }

        return propriete;
    }

    private static ValueConverter ConvertisseurPour(Type valeur)
    {
        // La propriété stockée (auto-propriété) ; une propriété calculée (=>) n'a pas de champ.
        var interne = valeur.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Single(p => p.GetMethod is not null && p.DeclaringType == valeur
                && valeur.GetField($"<{p.Name}>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance) is not null);
        return (ValueConverter)Activator.CreateInstance(typeof(ConvertisseurValeur<,>).MakeGenericType(valeur, interne.PropertyType), interne)!;
    }

    /// <summary>Champ privé d'une collection de l'agrégat (List&lt;T&gt; _xxx) en accès par champ.</summary>
    public static void ParChamp(this INavigationBase navigation)
    {
        ArgumentNullException.ThrowIfNull(navigation);
        ((IMutableNavigationBase)navigation).SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
