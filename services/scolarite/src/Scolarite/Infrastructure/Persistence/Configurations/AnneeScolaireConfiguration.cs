using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Infrastructure.Persistence.Configurations;

internal sealed class AnneeScolaireConfiguration : IEntityTypeConfiguration<AnneeScolaire>
{
    public void Configure(EntityTypeBuilder<AnneeScolaire> builder)
    {
        builder.ToTable("annees_scolaires", ScolariteDbContext.SchemaEcole);
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
        builder.HasIndex(a => new { a.TenantId, a.Debut }).IsUnique();
        builder.OwnsMany(a => a.Periodes, p =>
        {
            p.ToTable("periodes", ScolariteDbContext.SchemaEcole);
            p.WithOwner().HasForeignKey("AnneeScolaireId");
            p.HasKey(x => x.Id);
            p.Property(x => x.Id).ValueGeneratedNever();
        });
        builder.Navigation(a => a.Periodes).HasField("_periodes").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
