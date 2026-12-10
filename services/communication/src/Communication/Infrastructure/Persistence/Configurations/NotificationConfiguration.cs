using Communication.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Communication.Infrastructure.Persistence.Configurations;

internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("notifications");
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Id).ValueGeneratedNever();
        builder.Property(n => n.Contenu).HasMaxLength(2000);
        builder.ComplexProperty(n => n.Destinataire, d =>
        {
            d.Property(x => x.Utilisateur).HasColumnName("utilisateur_id");
            d.Property(x => x.ALApplication).HasColumnName("a_l_application");
            d.Property(x => x.Telephone).HasColumnName("telephone").HasMaxLength(20);
            d.Property(x => x.Email).HasColumnName("email").HasMaxLength(254);
        });
        builder.HasIndex(n => new { n.TenantId, n.Statut });
        builder.HasIndex(n => n.CreeeLe);
        builder.OwnsMany(n => n.Tentatives, t =>
        {
            t.ToTable("tentatives_envoi");
            t.WithOwner().HasForeignKey("NotificationId");
            t.HasKey(x => x.Id);
            t.Property(x => x.Id).ValueGeneratedNever();
            t.Property(x => x.Erreur).HasMaxLength(500);
        });
        builder.Navigation(n => n.Tentatives).HasField("_tentatives").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
