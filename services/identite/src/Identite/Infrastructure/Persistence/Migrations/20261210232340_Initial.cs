using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identite.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                name: "demandes_otp",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    telephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    code = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    demandee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    expire_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    essais = table.Column<int>(type: "int", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_demandes_otp", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ecoles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    groupe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    creee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    motif_suspension = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    bareme = table.Column<int>(type: "int", nullable: false),
                    devise = table.Column<string>(type: "nchar(3)", nullable: false),
                    logo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    type_periode = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ecoles", x => x.id);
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
                name: "groupes_scolaires",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    cree_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_groupes_scolaires", x => x.id);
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
                name: "openiddict_applications",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    application_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    client_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    client_secret = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    client_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    concurrency_token = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    consent_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    display_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    display_names = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    json_web_key_set = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    permissions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    post_logout_redirect_uris = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    properties = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    redirect_uris = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    requirements = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    settings = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_openiddict_applications", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "openiddict_scopes",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    concurrency_token = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    descriptions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    display_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    display_names = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    properties = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    resources = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_openiddict_scopes", x => x.id);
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
                name: "sessions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    utilisateur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    jeton = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    ouverte_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    derniere_utilisation_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    expire_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    appareil_identifiant = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    appareil_libelle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sessions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "utilisateurs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    mode_connexion = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    telephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    mot_de_passe = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    cree_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_utilisateurs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "openiddict_authorizations",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    application_id = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    concurrency_token = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    creation_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    properties = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    scopes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    subject = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_openiddict_authorizations", x => x.id);
                    table.ForeignKey(
                        name: "fk_openiddict_authorizations_openiddict_applications_application_id",
                        column: x => x.application_id,
                        principalTable: "openiddict_applications",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "attributions_roles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    role = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    etat = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    attribue_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    retire_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    utilisateur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_attributions_roles", x => x.id);
                    table.ForeignKey(
                        name: "fk_attributions_roles_utilisateurs_utilisateur_id",
                        column: x => x.utilisateur_id,
                        principalTable: "utilisateurs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "enfants_suivis",
                columns: table => new
                {
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    utilisateur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_enfants_suivis", x => new { x.utilisateur_id, x.ecole_id, x.eleve_id });
                    table.ForeignKey(
                        name: "fk_enfants_suivis_utilisateurs_utilisateur_id",
                        column: x => x.utilisateur_id,
                        principalTable: "utilisateurs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "openiddict_tokens",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    application_id = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    authorization_id = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    concurrency_token = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    creation_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    expiration_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    payload = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    properties = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    redemption_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    reference_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    subject = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    type = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_openiddict_tokens", x => x.id);
                    table.ForeignKey(
                        name: "fk_openiddict_tokens_openiddict_applications_application_id",
                        column: x => x.application_id,
                        principalTable: "openiddict_applications",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_openiddict_tokens_openiddict_authorizations_authorization_id",
                        column: x => x.authorization_id,
                        principalTable: "openiddict_authorizations",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_attributions_roles_utilisateur_id",
                table: "attributions_roles",
                column: "utilisateur_id");

            migrationBuilder.CreateIndex(
                name: "ix_commandes_hors_ligne_tenant_id",
                table: "commandes_hors_ligne",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_demandes_otp_expire_le",
                table: "demandes_otp",
                column: "expire_le");

            migrationBuilder.CreateIndex(
                name: "ix_demandes_otp_telephone_demandee_le",
                table: "demandes_otp",
                columns: new[] { "telephone", "demandee_le" });

            migrationBuilder.CreateIndex(
                name: "ix_ecoles_groupe",
                table: "ecoles",
                column: "groupe_id");

            migrationBuilder.CreateIndex(
                name: "ix_enfants_suivis_ecole_id_eleve_id",
                table: "enfants_suivis",
                columns: new[] { "ecole_id", "eleve_id" });

            migrationBuilder.CreateIndex(
                name: "ix_openiddict_applications_client_id",
                table: "openiddict_applications",
                column: "client_id",
                unique: true,
                filter: "[client_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_openiddict_authorizations_application_id_status_subject_type",
                table: "openiddict_authorizations",
                columns: new[] { "application_id", "status", "subject", "type" });

            migrationBuilder.CreateIndex(
                name: "ix_openiddict_scopes_name",
                table: "openiddict_scopes",
                column: "name",
                unique: true,
                filter: "[name] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_openiddict_tokens_application_id_status_subject_type",
                table: "openiddict_tokens",
                columns: new[] { "application_id", "status", "subject", "type" });

            migrationBuilder.CreateIndex(
                name: "ix_openiddict_tokens_authorization_id",
                table: "openiddict_tokens",
                column: "authorization_id");

            migrationBuilder.CreateIndex(
                name: "ix_openiddict_tokens_reference_id",
                table: "openiddict_tokens",
                column: "reference_id",
                unique: true,
                filter: "[reference_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_outbox_a_publier",
                table: "outbox",
                column: "occurred_at",
                filter: "processed_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_sessions_expire_le",
                table: "sessions",
                column: "expire_le");

            migrationBuilder.CreateIndex(
                name: "ix_sessions_jeton",
                table: "sessions",
                column: "jeton",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_sessions_utilisateur",
                table: "sessions",
                column: "utilisateur_id");

            migrationBuilder.CreateIndex(
                name: "ix_utilisateurs_email",
                table: "utilisateurs",
                column: "email",
                unique: true,
                filter: "email IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_utilisateurs_telephone",
                table: "utilisateurs",
                column: "telephone",
                unique: true,
                filter: "telephone IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "attributions_roles");

            migrationBuilder.DropTable(
                name: "commandes_hors_ligne");

            migrationBuilder.DropTable(
                name: "demandes_otp");

            migrationBuilder.DropTable(
                name: "ecoles");

            migrationBuilder.DropTable(
                name: "ecoles_actives");

            migrationBuilder.DropTable(
                name: "enfants_suivis");

            migrationBuilder.DropTable(
                name: "groupes_scolaires");

            migrationBuilder.DropTable(
                name: "inbox");

            migrationBuilder.DropTable(
                name: "openiddict_scopes");

            migrationBuilder.DropTable(
                name: "openiddict_tokens");

            migrationBuilder.DropTable(
                name: "outbox");

            migrationBuilder.DropTable(
                name: "sessions");

            migrationBuilder.DropTable(
                name: "utilisateurs");

            migrationBuilder.DropTable(
                name: "openiddict_authorizations");

            migrationBuilder.DropTable(
                name: "openiddict_applications");
        }
    }
}
