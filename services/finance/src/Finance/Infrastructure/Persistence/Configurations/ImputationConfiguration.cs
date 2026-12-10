using BuildingBlocks.Persistence.Conventions;
using Finance.Domain.Encaissement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class ImputationConfiguration : IEntityTypeConfiguration<Imputation>
{
    public void Configure(EntityTypeBuilder<Imputation> builder)
    {
        builder.ToTable("imputations");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedNever();
        builder.Argent(i => i.Montant, "montant");
        builder.HasIndex(i => i.Echeance);
    }
}
