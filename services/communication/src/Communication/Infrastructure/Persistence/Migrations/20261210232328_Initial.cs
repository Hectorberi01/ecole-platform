using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Communication.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "annonces",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    auteur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    titre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    corps = table.Column<string>(type: "nvarchar(max)", maxLength: 8000, nullable: false),
                    cible = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    publiee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_annonces", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "annuaire_direction",
                columns: table => new
                {
                    attribution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    utilisateur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    role = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_annuaire_direction", x => x.attribution_id);
                });

            migrationBuilder.CreateTable(
                name: "annuaire_eleves",
                columns: table => new
                {
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    prenoms = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_annuaire_eleves", x => x.eleve_id);
                });

            migrationBuilder.CreateTable(
                name: "annuaire_tuteurs",
                columns: table => new
                {
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tuteur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    telephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    utilisateur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_annuaire_tuteurs", x => new { x.eleve_id, x.tuteur_id });
                });

            migrationBuilder.CreateTable(
                name: "annuaire_utilisateurs",
                columns: table => new
                {
                    utilisateur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    telephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_annuaire_utilisateurs", x => x.utilisateur_id);
                });

            migrationBuilder.CreateTable(
                name: "commandes_hors_ligne",
                columns: table => new
                {
                    identifiant_client = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    commande = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    reponse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    enregistree_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_commandes_hors_ligne", x => x.identifiant_client);
                });

            migrationBuilder.CreateTable(
                name: "conversations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    sujet = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_conversations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ecoles_actives",
                columns: table => new
                {
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    vue_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ecoles_actives", x => x.ecole_id);
                });

            migrationBuilder.CreateTable(
                name: "envois_a_faire",
                columns: table => new
                {
                    notification_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    priorite = table.Column<int>(type: "int", nullable: false),
                    disponible_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    verrou_jusqu_a = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    tentatives = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_envois_a_faire", x => x.notification_id);
                });

            migrationBuilder.CreateTable(
                name: "inbox",
                columns: table => new
                {
                    event_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    topic = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    event_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    processed_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inbox", x => x.event_id);
                });

            migrationBuilder.CreateTable(
                name: "modeles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    evenement = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    langue = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    texte = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    revision = table.Column<int>(type: "int", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_modeles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "notifications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    evenement = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    contenu = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    creee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    a_l_application = table.Column<bool>(type: "bit", nullable: false),
                    email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    telephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    utilisateur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notifications", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "outbox",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    topic = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    message_key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    event_version = table.Column<int>(type: "int", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    payload = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    traceparent = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    occurred_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    processed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    attempts = table.Column<int>(type: "int", nullable: false),
                    last_error = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_outbox", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "preferences",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    utilisateur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    langue = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_preferences", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "quotas_sms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    inclus_mensuel = table.Column<int>(type: "int", nullable: false),
                    inclus_restant = table.Column<int>(type: "int", nullable: false),
                    achetes = table.Column<int>(type: "int", nullable: false),
                    mois_renouvele = table.Column<DateOnly>(type: "date", nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_quotas_sms", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rendez_vous",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    demandeur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    interlocuteur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    objet = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    motif = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    debut = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    duree = table.Column<TimeSpan>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rendez_vous", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "messages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    auteur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    texte = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    envoye_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    conversation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_messages", x => x.id);
                    table.ForeignKey(
                        name: "fk_messages_conversations_conversation_id",
                        column: x => x.conversation_id,
                        principalTable: "conversations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "participants",
                columns: table => new
                {
                    utilisateur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    conversation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    rejoint_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    lu_jusqu_a = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_participants", x => new { x.conversation_id, x.utilisateur_id });
                    table.ForeignKey(
                        name: "fk_participants_conversations_conversation_id",
                        column: x => x.conversation_id,
                        principalTable: "conversations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tentatives_envoi",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    canal = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    reussie = table.Column<bool>(type: "bit", nullable: false),
                    erreur = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    tentee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    notification_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tentatives_envoi", x => x.id);
                    table.ForeignKey(
                        name: "fk_tentatives_envoi_notifications_notification_id",
                        column: x => x.notification_id,
                        principalTable: "notifications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "desinscriptions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    canal = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    evenement = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    desinscrit_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    preferences_contact_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_desinscriptions", x => x.id);
                    table.ForeignKey(
                        name: "fk_desinscriptions_preferences_preferences_contact_id",
                        column: x => x.preferences_contact_id,
                        principalTable: "preferences",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_annonces_tenant_id",
                table: "annonces",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_annonces_tenant_id_publiee_le",
                table: "annonces",
                columns: new[] { "tenant_id", "publiee_le" });

            migrationBuilder.CreateIndex(
                name: "ix_annuaire_direction_tenant_id",
                table: "annuaire_direction",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_annuaire_eleves_classe_id",
                table: "annuaire_eleves",
                column: "classe_id");

            migrationBuilder.CreateIndex(
                name: "ix_annuaire_eleves_tenant_id",
                table: "annuaire_eleves",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_annuaire_tuteurs_tenant_id",
                table: "annuaire_tuteurs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_annuaire_tuteurs_tuteur_id",
                table: "annuaire_tuteurs",
                column: "tuteur_id");

            migrationBuilder.CreateIndex(
                name: "ix_commandes_hors_ligne_tenant_id",
                table: "commandes_hors_ligne",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_conversations_tenant_id",
                table: "conversations",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_desinscriptions_preferences_contact_id",
                table: "desinscriptions",
                column: "preferences_contact_id");

            migrationBuilder.CreateIndex(
                name: "ix_desinscriptions_tenant_id",
                table: "desinscriptions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_envois_a_faire_priorite_disponible_le",
                table: "envois_a_faire",
                columns: new[] { "priorite", "disponible_le" });

            migrationBuilder.CreateIndex(
                name: "ix_messages_conversation_id_envoye_le",
                table: "messages",
                columns: new[] { "conversation_id", "envoye_le" });

            migrationBuilder.CreateIndex(
                name: "ix_messages_tenant_id",
                table: "messages",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_modeles_tenant_id",
                table: "modeles",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_modeles_tenant_id_evenement_langue",
                table: "modeles",
                columns: new[] { "tenant_id", "evenement", "langue" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_notifications_creee_le",
                table: "notifications",
                column: "creee_le");

            migrationBuilder.CreateIndex(
                name: "ix_notifications_tenant_id",
                table: "notifications",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_notifications_tenant_id_statut",
                table: "notifications",
                columns: new[] { "tenant_id", "statut" });

            migrationBuilder.CreateIndex(
                name: "ix_outbox_a_publier",
                table: "outbox",
                column: "occurred_at",
                filter: "processed_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_participants_tenant_id",
                table: "participants",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_participants_utilisateur_id",
                table: "participants",
                column: "utilisateur_id");

            migrationBuilder.CreateIndex(
                name: "ix_preferences_tenant_id",
                table: "preferences",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_preferences_tenant_id_utilisateur_id",
                table: "preferences",
                columns: new[] { "tenant_id", "utilisateur_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_quotas_sms_tenant_id",
                table: "quotas_sms",
                column: "tenant_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_rendez_vous_tenant_id",
                table: "rendez_vous",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_rendez_vous_tenant_id_demandeur_id",
                table: "rendez_vous",
                columns: new[] { "tenant_id", "demandeur_id" });

            migrationBuilder.CreateIndex(
                name: "ix_rendez_vous_tenant_id_interlocuteur_id",
                table: "rendez_vous",
                columns: new[] { "tenant_id", "interlocuteur_id" });

            migrationBuilder.CreateIndex(
                name: "ix_tentatives_envoi_notification_id",
                table: "tentatives_envoi",
                column: "notification_id");

            migrationBuilder.CreateIndex(
                name: "ix_tentatives_envoi_tenant_id",
                table: "tentatives_envoi",
                column: "tenant_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "annonces");

            migrationBuilder.DropTable(
                name: "annuaire_direction");

            migrationBuilder.DropTable(
                name: "annuaire_eleves");

            migrationBuilder.DropTable(
                name: "annuaire_tuteurs");

            migrationBuilder.DropTable(
                name: "annuaire_utilisateurs");

            migrationBuilder.DropTable(
                name: "commandes_hors_ligne");

            migrationBuilder.DropTable(
                name: "desinscriptions");

            migrationBuilder.DropTable(
                name: "ecoles_actives");

            migrationBuilder.DropTable(
                name: "envois_a_faire");

            migrationBuilder.DropTable(
                name: "inbox");

            migrationBuilder.DropTable(
                name: "messages");

            migrationBuilder.DropTable(
                name: "modeles");

            migrationBuilder.DropTable(
                name: "outbox");

            migrationBuilder.DropTable(
                name: "participants");

            migrationBuilder.DropTable(
                name: "quotas_sms");

            migrationBuilder.DropTable(
                name: "rendez_vous");

            migrationBuilder.DropTable(
                name: "tentatives_envoi");

            migrationBuilder.DropTable(
                name: "preferences");

            migrationBuilder.DropTable(
                name: "conversations");

            migrationBuilder.DropTable(
                name: "notifications");
        }
    }
}
