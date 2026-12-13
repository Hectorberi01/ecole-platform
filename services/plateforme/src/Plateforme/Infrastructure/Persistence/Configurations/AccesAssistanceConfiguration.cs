using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plateforme.Domain.Support;

namespace Plateforme.Infrastructure.Persistence.Configurations;

/// <summary>acces_assistance en ajout seul : seule la colonne statut reste modifiable, et uniquement d'Accorde à Revoque.</summary>
internal sealed class AccesAssistanceConfiguration : IEntityTypeConfiguration<AccesAssistance>
{
    public void Configure(EntityTypeBuilder<AccesAssistance> builder)
    {
        builder.ToTable("acces_assistance", t => t.HasTrigger(PlateformeDbContext.TriggerAcces)).SansTenant().AjoutSeul();
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
        builder.Property(a => a.Agent).HasColumnName("agent_id");
        builder.Property(a => a.Motif).EnValeur(500);
        builder.HasIndex(a => a.Ecole);
        builder.ComplexProperty(a => a.Fenetre, f =>
        {
            f.Property(x => x.Debut).HasColumnName("debut");
            f.Property(x => x.Fin).HasColumnName("fin");
        });
    }
}
