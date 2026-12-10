using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Rh.Domain.Paie;

namespace Rh.Infrastructure.Persistence.Configurations;

internal sealed class PeriodeDePaieConfiguration : IEntityTypeConfiguration<PeriodeDePaie>
{
    public void Configure(EntityTypeBuilder<PeriodeDePaie> builder)
    {
        builder.ToTable("periodes_paie");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.ComplexProperty(p => p.Mois, m =>
        {
            m.Property(x => x.Annee).HasColumnName("annee");
            m.Property(x => x.Mois).HasColumnName("mois");
        });
        builder.Property(p => p.Plafond).HasColumnName("plafond_avance").HasPrecision(5, 2)
            .HasConversion(new ValueConverter<PlafondAvance, decimal>(p => p.Part.Valeur, v => PlafondAvance.De(Pourcentage.Depuis(v).Value)));
        builder.Ignore(p => p.MasseSalariale);
        builder.HasMany(p => p.Bulletins).WithOne().HasForeignKey("PeriodeDePaieId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(p => p.Bulletins).HasField("_bulletins").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
    }
}
