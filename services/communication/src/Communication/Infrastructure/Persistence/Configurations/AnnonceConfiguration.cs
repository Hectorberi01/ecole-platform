using Communication.Domain.Annonces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Communication.Infrastructure.Persistence.Configurations;

internal sealed class AnnonceConfiguration : IEntityTypeConfiguration<Annonce>
{
    public void Configure(EntityTypeBuilder<Annonce> builder)
    {
        builder.ToTable("annonces");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
        builder.Property(a => a.Auteur).HasColumnName("auteur_id");
        builder.Property(a => a.Titre).HasMaxLength(200);
        builder.Property(a => a.Corps).HasMaxLength(8000);

        // Cible : « Type » ou « Classes:id1,id2 ».
        builder.Property(a => a.Cible)
            .HasConversion(new ValueConverter<CibleAnnonce, string>(
                c => c.Classes.Count == 0 ? c.Type.ToString() : $"{c.Type}:{string.Join(',', c.Classes)}",
                v => LireCible(v)))
            .HasColumnName("cible");
        builder.HasIndex(a => new { a.TenantId, a.PublieeLe });
    }

    private static CibleAnnonce LireCible(string valeur)
    {
        var parties = valeur.Split(':', 2);
        var classes = parties.Length == 2 ? parties[1].Split(',').Select(Guid.Parse) : null;
        return CibleAnnonce.Depuis(Enum.Parse<TypeCible>(parties[0]), classes).Value;
    }
}
