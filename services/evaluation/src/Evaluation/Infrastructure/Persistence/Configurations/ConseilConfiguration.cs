using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Conseil = Evaluation.Domain.ConseilDeClasse.ConseilDeClasse;

namespace Evaluation.Infrastructure.Persistence.Configurations;

internal sealed class ConseilConfiguration : IEntityTypeConfiguration<Conseil>
{
    public void Configure(EntityTypeBuilder<Conseil> builder)
    {
        builder.ToTable("conseils_classe");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Classe).HasColumnName("classe_id");
        builder.Property(c => c.Periode).HasColumnName("periode_id");
        builder.HasIndex(c => new { c.TenantId, c.Classe, c.Periode }).IsUnique();
        builder.OwnsMany(c => c.Decisions, d =>
        {
            d.ToTable("decisions");
            d.WithOwner().HasForeignKey("ConseilDeClasseId");
            d.HasKey(x => x.Id);
            d.Property(x => x.Id).ValueGeneratedNever();
            d.Property(x => x.Eleve).HasColumnName("eleve_id");
            d.Property(x => x.Commentaire).HasMaxLength(500);
        });
        builder.Navigation(c => c.Decisions).HasField("_decisions").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
