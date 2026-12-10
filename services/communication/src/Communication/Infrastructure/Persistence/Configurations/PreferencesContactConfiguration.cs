using Communication.Domain.Preferences;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Communication.Infrastructure.Persistence.Configurations;

internal sealed class PreferencesContactConfiguration : IEntityTypeConfiguration<PreferencesContact>
{
    public void Configure(EntityTypeBuilder<PreferencesContact> builder)
    {
        builder.ToTable("preferences");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.Property(p => p.Utilisateur).HasColumnName("utilisateur_id");
        builder.HasIndex(p => new { p.TenantId, p.Utilisateur }).IsUnique();
        builder.OwnsMany(p => p.Desinscriptions, d =>
        {
            d.ToTable("desinscriptions");
            d.WithOwner().HasForeignKey("PreferencesContactId");
            d.HasKey(x => x.Id);
            d.Property(x => x.Id).ValueGeneratedNever();
        });
        builder.Navigation(p => p.Desinscriptions).HasField("_desinscriptions").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
