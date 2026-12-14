using Finance.Domain.Recouvrement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class ActionRelanceConfiguration : IEntityTypeConfiguration<ActionRelance>
{
    public void Configure(EntityTypeBuilder<ActionRelance> builder)
    {
        builder.ToTable("actions_relance");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
        builder.Property(a => a.Type).HasMaxLength(20);
        builder.Property(a => a.Palier).HasMaxLength(20);
        builder.Property(a => a.Resultat).HasMaxLength(20);
        builder.Property(a => a.Note).HasMaxLength(500);
        builder.Ignore(a => a.EstUnSms);
    }
}
