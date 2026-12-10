using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EvaluationNotee = Evaluation.Domain.Notes.Evaluation;

namespace Evaluation.Infrastructure.Persistence.Configurations;

internal sealed class EvaluationNoteeConfiguration : IEntityTypeConfiguration<EvaluationNotee>
{
    public void Configure(EntityTypeBuilder<EvaluationNotee> builder)
    {
        builder.ToTable("evaluations");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Classe).HasColumnName("classe_id");
        builder.Property(e => e.Periode).HasColumnName("periode_id");
        builder.Property(e => e.Enseignant).HasColumnName("enseignant_id");
        builder.Property(e => e.Matiere).EnValeur(20);
        builder.Property(e => e.Bareme).EnValeur();
        builder.HasIndex(e => new { e.TenantId, e.Classe, e.Periode });
        builder.HasMany(e => e.Notes).WithOne().HasForeignKey("EvaluationId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(e => e.Notes).HasField("_notes").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
    }
}
