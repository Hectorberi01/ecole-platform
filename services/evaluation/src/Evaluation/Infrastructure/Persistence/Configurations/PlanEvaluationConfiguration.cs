using BuildingBlocks.Persistence.Conventions;
using Evaluation.Domain.Programme;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Evaluation.Infrastructure.Persistence.Configurations;

internal sealed class PlanEvaluationConfiguration : IEntityTypeConfiguration<PlanEvaluation>
{
    public void Configure(EntityTypeBuilder<PlanEvaluation> builder)
    {
        builder.ToTable("plans_evaluation");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.Property(p => p.AnneeScolaire).HasColumnName("annee_scolaire_id");
        builder.Property(p => p.Niveau).HasMaxLength(30);
        builder.Property(p => p.Serie).HasMaxLength(10);
        builder.HasIndex(p => new { p.TenantId, p.AnneeScolaire, p.Niveau, p.Serie }).IsUnique().HasFilter(null); // Sans filtre : SQL Server tient les NULL pour égaux (une seule série vide par niveau).
        builder.ComplexProperty(p => p.Poids, poids =>
        {
            poids.Property(x => x.Interrogations).HasColumnName("poids_interrogations");
            poids.Property(x => x.Devoirs).HasColumnName("poids_devoirs");
            poids.Property(x => x.Compositions).HasColumnName("poids_compositions");
        });
        builder.OwnsMany(p => p.Matieres, m =>
        {
            m.ToTable("matieres_coefficients");
            m.WithOwner().HasForeignKey("PlanEvaluationId");
            m.HasKey(x => x.Id);
            m.Property(x => x.Id).ValueGeneratedNever();
            m.Property(x => x.Code).EnValeur(20).HasColumnName("matiere");
            m.Property(x => x.Libelle).HasMaxLength(100);
            m.Property(x => x.Coefficient).EnValeur();
        });
        builder.Navigation(p => p.Matieres).HasField("_matieres").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
