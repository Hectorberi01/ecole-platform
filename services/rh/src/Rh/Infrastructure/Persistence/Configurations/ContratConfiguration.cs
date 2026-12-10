using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rh.Domain.Contrats;

namespace Rh.Infrastructure.Persistence.Configurations;

internal sealed class ContratConfiguration : IEntityTypeConfiguration<Contrat>
{
    public void Configure(EntityTypeBuilder<Contrat> builder)
    {
        builder.ToTable("contrats");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.ComplexProperty(c => c.Periode, p =>
        {
            p.Property(x => x.Debut).HasColumnName("debut");
            p.Property(x => x.Fin).HasColumnName("fin");
        });

        // Un contrat en cours par employé.
        builder.HasIndex(c => new { c.TenantId, c.Employe }).IsUnique().HasFilter("statut = 'EnCours'");
    }
}
