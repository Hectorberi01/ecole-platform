using Communication.Domain.Messagerie;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Communication.Infrastructure.Persistence.Configurations;

internal sealed class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("conversations");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Sujet).HasMaxLength(200);
        builder.OwnsMany(c => c.Participants, p =>
        {
            p.ToTable("participants");
            p.WithOwner().HasForeignKey("ConversationId");
            p.Property(x => x.Id).HasColumnName("utilisateur_id").ValueGeneratedNever();
            p.HasKey("ConversationId", nameof(Participant.Id));
            p.HasIndex(x => x.Id);
        });
        builder.Navigation(c => c.Participants).HasField("_participants").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.OwnsMany(c => c.Messages, m =>
        {
            m.ToTable("messages");
            m.WithOwner().HasForeignKey("ConversationId");
            m.HasKey(x => x.Id);
            m.Property(x => x.Id).ValueGeneratedNever();
            m.Property(x => x.Auteur).HasColumnName("auteur_id");
            m.Property(x => x.Texte).HasMaxLength(4000);
            m.HasIndex("ConversationId", nameof(Message.EnvoyeLe));
        });
        builder.Navigation(c => c.Messages).HasField("_messages").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
