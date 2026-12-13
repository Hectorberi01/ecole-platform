using BuildingBlocks.Persistence.Lecture;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Persistence.Socle;

public static class TablesSocle
{
    public const string AucuneEcole = "00000000-0000-0000-0000-000000000000";

    private static readonly string[] TablesMessagerie = ["outbox", "inbox"];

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
            b.Property(c => c.Reponse).HasColumnType("nvarchar(max)");
        });
    }

    /// <summary>Toute école vue dans l'outbox ou l'inbox entre dans ecoles_actives (trigger, une fois).</summary>
    internal static IEnumerable<string> SqlEcolesActives =>
        TablesMessagerie.Select(table => $$"""
            CREATE OR ALTER TRIGGER [dbo].[{{Declencheur}}_{{table}}] ON [dbo].[{{table}}] AFTER INSERT AS
            BEGIN
                SET NOCOUNT ON;
                INSERT INTO [dbo].[ecoles_actives] (ecole_id, vue_le)
                SELECT DISTINCT i.tenant_id, SYSDATETIMEOFFSET() FROM inserted i
                WHERE i.tenant_id <> '{{AucuneEcole}}'
                  AND NOT EXISTS (SELECT 1 FROM [dbo].[ecoles_actives] e WITH (UPDLOCK, HOLDLOCK) WHERE e.ecole_id = i.tenant_id);
            END
            """);

    /// <summary>Préfixe des triggers de l'outbox et de l'inbox (déclarés au modèle : EF n'utilise pas OUTPUT sur ces tables).</summary>
    public const string Declencheur = "noter_ecole_active";

    /// <summary>Écoles actives du service, pour les tâches planifiées.</summary>
    public static Task<IReadOnlyList<Guid>> EcolesActivesAsync(this DbContext db, CancellationToken cancellationToken) =>
        db.ListeAsync<Guid>("SELECT ecole_id FROM ecoles_actives ORDER BY ecole_id", null, cancellationToken);
}
