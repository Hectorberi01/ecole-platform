using BuildingBlocks.Persistence.Lecture;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Persistence.Socle;

public static class TablesSocle
{
    public const string AucuneEcole = "00000000-0000-0000-0000-000000000000";

    internal static void Appliquer(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EcoleActive>(b =>
        {
            b.ToTable("ecoles_actives");
            b.HasAnnotation("Ecole:SansTenant", true);
            b.HasKey(e => e.EcoleId);
        });

        // tenant_id caché (RLS) ajouté par TenantPartout.
        modelBuilder.Entity<CommandeHorsLigne>(b =>
        {
            b.ToTable("commandes_hors_ligne");
            b.HasKey(c => c.IdentifiantClient);
            b.Property(c => c.Commande).HasMaxLength(200);
            b.Property(c => c.Reponse).HasColumnType("jsonb");
        });
    }

    /// <summary>Toute école vue dans l'outbox ou l'inbox entre dans ecoles_actives (trigger, une fois).</summary>
    internal static IEnumerable<string> SqlEcolesActives =>
    [
        $$"""
        CREATE OR REPLACE FUNCTION noter_ecole_active() RETURNS trigger AS $$
        BEGIN
            IF NEW.tenant_id <> '{{AucuneEcole}}' THEN
                INSERT INTO ecoles_actives (ecole_id, vue_le) VALUES (NEW.tenant_id, now()) ON CONFLICT (ecole_id) DO NOTHING;
            END IF;
            RETURN NEW;
        END $$ LANGUAGE plpgsql;
        """,
        "DROP TRIGGER IF EXISTS noter_ecole_active ON outbox",
        "CREATE TRIGGER noter_ecole_active AFTER INSERT ON outbox FOR EACH ROW EXECUTE FUNCTION noter_ecole_active()",
        "DROP TRIGGER IF EXISTS noter_ecole_active ON inbox",
        "CREATE TRIGGER noter_ecole_active AFTER INSERT ON inbox FOR EACH ROW EXECUTE FUNCTION noter_ecole_active()",
    ];

    /// <summary>Écoles actives du service, pour les tâches planifiées.</summary>
    public static Task<IReadOnlyList<Guid>> EcolesActivesAsync(this DbContext db, CancellationToken cancellationToken) =>
        db.ListeAsync<Guid>("SELECT ecole_id FROM ecoles_actives ORDER BY ecole_id", null, cancellationToken);
}
