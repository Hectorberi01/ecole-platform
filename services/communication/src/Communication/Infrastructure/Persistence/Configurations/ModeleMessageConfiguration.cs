using Communication.Domain.Modeles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Communication.Infrastructure.Persistence.Configurations;

internal sealed class ModeleMessageConfiguration : IEntityTypeConfiguration<ModeleMessage>
{
    public void Configure(EntityTypeBuilder<ModeleMessage> builder)
    {
        builder.ToTable("modeles");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).ValueGeneratedNever();

        // Les variables se déduisent du texte : seul le texte est stocké.
        builder.Property(m => m.Contenu)
            .HasConversion(new ValueConverter<ContenuModele, string>(c => c.Texte, v => ContenuModele.Depuis(v).Value))
            .HasColumnName("texte")
            .HasMaxLength(2000);
        builder.HasIndex(m => new { m.TenantId, m.Evenement, m.Langue }).IsUnique();
    }
}
