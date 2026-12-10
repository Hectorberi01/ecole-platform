using Communication.Domain.Quotas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Communication.Infrastructure.Persistence.Configurations;

internal sealed class QuotaSmsConfiguration : IEntityTypeConfiguration<QuotaSms>
{
    public void Configure(EntityTypeBuilder<QuotaSms> builder)
    {
        builder.ToTable("quotas_sms");
        builder.HasKey(q => q.Id);
        builder.Property(q => q.Id).ValueGeneratedNever();
        builder.Ignore(q => q.Solde);
        builder.HasIndex(q => q.TenantId).IsUnique();
    }
}
