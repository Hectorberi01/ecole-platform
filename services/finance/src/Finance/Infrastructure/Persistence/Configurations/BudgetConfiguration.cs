using System.Text.Json;
using BuildingBlocks.Domain;
using Finance.Domain.Depenses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Finance.Infrastructure.Persistence.Configurations;

/// <summary>Plafonds et consommation par catégorie en JSON ({"Fournitures": 150000}, montants XOF).</summary>
internal sealed class BudgetConfiguration : IEntityTypeConfiguration<Budget>
{
    public void Configure(EntityTypeBuilder<Budget> builder)
    {
        builder.ToTable("budgets");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();
        builder.Property(b => b.AnneeScolaire).HasColumnName("annee_scolaire_id");
        builder.HasIndex(b => new { b.TenantId, b.AnneeScolaire }).IsUnique();
        builder.Ignore(b => b.Plafonds);
        builder.Ignore(b => b.Consomme);
        builder.Property<Dictionary<CategorieDepense, Money>>("_plafonds").HasColumnName("plafonds").HasColumnType("nvarchar(max)")
            .HasConversion(MontantsJson.Convertisseur, MontantsJson.Comparateur);
        builder.Property<Dictionary<CategorieDepense, Money>>("_consomme").HasColumnName("consomme").HasColumnType("nvarchar(max)")
            .HasConversion(MontantsJson.Convertisseur, MontantsJson.Comparateur);
        builder.Property<HashSet<DepenseId>>("_depenses").HasColumnName("depenses").HasColumnType("nvarchar(max)")
            .HasConversion(
                new ValueConverter<HashSet<DepenseId>, string>(
                    d => JsonSerializer.Serialize(d.Select(x => x.Value), (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<Guid[]>(v, (JsonSerializerOptions?)null)!.Select(x => new DepenseId(x)).ToHashSet()),
                new ValueComparer<HashSet<DepenseId>>((a, b) => a!.SetEquals(b!), d => d.Count, d => d.ToHashSet()));
    }

    private static class MontantsJson
    {
        public static readonly ValueConverter<Dictionary<CategorieDepense, Money>, string> Convertisseur = new(
            d => JsonSerializer.Serialize(d.ToDictionary(x => x.Key.ToString(), x => x.Value.Amount), (JsonSerializerOptions?)null),
            v => JsonSerializer.Deserialize<Dictionary<string, long>>(v, (JsonSerializerOptions?)null)!
                .ToDictionary(x => Enum.Parse<CategorieDepense>(x.Key), x => Money.FromXof(x.Value)));

        public static readonly ValueComparer<Dictionary<CategorieDepense, Money>> Comparateur = new(
            (a, b) => a!.Count == b!.Count && a.All(x => b.ContainsKey(x.Key) && b[x.Key] == x.Value),
            d => d.Count,
            d => d.ToDictionary(x => x.Key, x => x.Value));
    }
}
