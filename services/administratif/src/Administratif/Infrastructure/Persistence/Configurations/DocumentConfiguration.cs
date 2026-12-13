using System.Text.Json;
using Administratif.Domain.Documents;
using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Administratif.Infrastructure.Persistence.Configurations;

/// <summary>Document délivré : contenu figé en JSON et son empreinte SHA-256 ; le PDF est dans le stockage objet verrouillé.</summary>
internal sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("documents");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.Eleve).HasColumnName("eleve_id");
        builder.Property(d => d.Numero).EnValeur(40);
        builder.HasIndex(d => new { d.TenantId, d.Numero }).IsUnique();
        builder.Property(d => d.Jeton).EnValeur(64).HasColumnName("jeton_verification");
        builder.HasIndex(d => d.Jeton).IsUnique();
        builder.Property(d => d.Pdf).HasMaxLength(300);
        builder.Property(d => d.MotifAnnulation).HasMaxLength(500);
        builder.ComplexProperty(d => d.Contenu, c =>
        {
            c.Property(x => x.Champs).HasColumnName("contenu").HasColumnType("nvarchar(max)").HasConversion(
                new ValueConverter<IReadOnlyDictionary<string, string>, string>(
                    d => JsonSerializer.Serialize(d, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<SortedDictionary<string, string>>(v, (JsonSerializerOptions?)null)!.AsReadOnly()),
                new ValueComparer<IReadOnlyDictionary<string, string>>(
                    (a, b) => a!.Count == b!.Count && a.All(x => b.ContainsKey(x.Key) && b[x.Key] == x.Value),
                    d => d.Count,
                    d => d));
            c.Property(x => x.Empreinte).HasColumnName("empreinte").HasMaxLength(64);
        });
    }
}
