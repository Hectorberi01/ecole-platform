using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plateforme.Domain.Support;

namespace Plateforme.Infrastructure.Persistence.Configurations;

internal sealed class TicketSupportConfiguration : IEntityTypeConfiguration<TicketSupport>
{
    public void Configure(EntityTypeBuilder<TicketSupport> builder)
    {
        builder.ToTable("tickets").SansTenant();
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();
        builder.Property(t => t.Sujet).HasMaxLength(200);
        builder.HasIndex(t => new { t.Ecole, t.Statut });
        builder.OwnsMany(t => t.Messages, m =>
        {
            m.ToTable("messages_tickets");
            m.WithOwner().HasForeignKey("TicketSupportId");
            m.Property<TicketSupportId>("TicketSupportId").HasColumnName("ticket_id");
            m.HasKey(x => x.Id);
            m.Property(x => x.Id).ValueGeneratedNever();
            m.Property(x => x.Texte).HasMaxLength(4000);
        });
        builder.Navigation(t => t.Messages).HasField("_messages").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
