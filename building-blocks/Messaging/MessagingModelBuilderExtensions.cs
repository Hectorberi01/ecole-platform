using BuildingBlocks.Messaging.Inbox;
using BuildingBlocks.Messaging.Outbox;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Messaging;

public static class MessagingModelBuilderExtensions
{
    /// <summary>Tables techniques outbox et inbox (hors RLS).</summary>
    public static ModelBuilder ApplyMessagingTables(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.Entity<OutboxMessage>(b =>
        {
            b.ToTable("outbox", t => t.HasTrigger("noter_ecole_active_outbox"));
            b.HasAnnotation("Ecole:SansTenant", true);
            b.HasKey(m => m.Id);
            b.Property(m => m.Id).HasColumnName("id");
            b.Property(m => m.Topic).HasColumnName("topic").HasMaxLength(200);
            b.Property(m => m.MessageKey).HasColumnName("message_key").HasMaxLength(200);
            b.Property(m => m.EventType).HasColumnName("type").HasMaxLength(200);
            b.Property(m => m.EventVersion).HasColumnName("event_version");
            b.Property(m => m.TenantId).HasColumnName("tenant_id");
            b.Property(m => m.Payload).HasColumnName("payload").HasColumnType("nvarchar(max)");
            b.Property(m => m.TraceParent).HasColumnName("traceparent").HasMaxLength(100);
            b.Property(m => m.OccurredAt).HasColumnName("occurred_at");
            b.Property(m => m.ProcessedAt).HasColumnName("processed_at");
            b.Property(m => m.Attempts).HasColumnName("attempts");
            b.Property(m => m.LastError).HasColumnName("last_error");
            b.HasIndex(m => m.OccurredAt).HasFilter("processed_at IS NULL").HasDatabaseName("ix_outbox_a_publier");
        });

        modelBuilder.Entity<InboxMessage>(b =>
        {
            b.ToTable("inbox", t => t.HasTrigger("noter_ecole_active_inbox"));
            b.HasAnnotation("Ecole:SansTenant", true);
            b.HasKey(m => m.EventId);
            b.Property(m => m.EventId).HasColumnName("event_id");
            b.Property(m => m.Topic).HasColumnName("topic").HasMaxLength(200);
            b.Property(m => m.EventType).HasColumnName("event_type").HasMaxLength(200);
            b.Property(m => m.TenantId).HasColumnName("tenant_id");
            b.Property(m => m.ProcessedAt).HasColumnName("processed_at");
        });

        return modelBuilder;
    }
}
