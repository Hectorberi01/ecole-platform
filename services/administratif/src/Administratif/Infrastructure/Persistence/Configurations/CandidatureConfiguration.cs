using Administratif.Domain.Examens;
using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Administratif.Infrastructure.Persistence.Configurations;

internal sealed class CandidatureConfiguration : IEntityTypeConfiguration<Candidature>
{
    public void Configure(EntityTypeBuilder<Candidature> builder)
    {
        builder.ToTable("candidatures");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Eleve).HasColumnName("eleve_id");
        builder.Property(c => c.Serie).HasMaxLength(10);
        builder.HasIndex(c => new { c.Session, c.Eleve }).IsUnique();
        builder.OwnsOne(c => c.Resultat, r =>
        {
            r.ToTable("resultats");
            r.WithOwner().HasForeignKey("CandidatureId");
            r.Property<CandidatureId>("CandidatureId").HasColumnName("candidature_id");
            r.HasKey("CandidatureId");
            r.Property(x => x.Id).HasColumnName("resultat_id");
            r.Property(x => x.Moyenne).HasPrecision(5, 2);
            r.Property(x => x.Mention).EnValeur(30);
        });
    }
}
