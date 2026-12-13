using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Administratif.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "candidatures",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    session_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    serie = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_candidatures", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cartes_eleves",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    annee_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    photo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    edition = table.Column<int>(type: "int", nullable: false),
                    jeton_qr = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cartes_eleves", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "classes_connues",
                columns: table => new
                {
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_classes_connues", x => x.classe_id);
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
                name: "demandes_documents",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    demandeur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    demandee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    document_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    motif_refus = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_demandes_documents", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "documents",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    numero = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    jeton_verification = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    pdf = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    delivre_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    motif_annulation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    contenu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    empreinte = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_documents", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dossiers_archive",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    conservation_annees = table.Column<int>(type: "int", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dossiers_archive", x => x.id);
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
                name: "eleves_connus",
                columns: table => new
                {
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    matricule = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    prenoms = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_eleves_connus", x => x.eleve_id);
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
                name: "sessions_examen",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    annee = table.Column<int>(type: "int", nullable: false),
                    date_limite = table.Column<DateOnly>(type: "date", nullable: false),
                    liste_close = table.Column<bool>(type: "bit", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sessions_examen", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "resultats",
                columns: table => new
                {
                    candidature_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    moyenne = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    mention = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    enregistre_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    resultat_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_resultats", x => x.candidature_id);
                    table.ForeignKey(
                        name: "fk_resultats_candidatures_id",
                        column: x => x.candidature_id,
                        principalTable: "candidatures",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "elements_archive",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nature = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    reference_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    libelle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    fichier = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    dossier_archive_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_elements_archive", x => x.id);
                    table.ForeignKey(
                        name: "fk_elements_archive_dossiers_archive_dossier_archive_id",
                        column: x => x.dossier_archive_id,
                        principalTable: "dossiers_archive",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_candidatures_session_eleve_id",
                table: "candidatures",
                columns: new[] { "session_id", "eleve_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_candidatures_tenant_id",
                table: "candidatures",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_cartes_eleves_jeton_qr",
                table: "cartes_eleves",
                column: "jeton_qr",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cartes_eleves_tenant_id",
                table: "cartes_eleves",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_cartes_eleves_tenant_id_eleve_id_annee_scolaire_id",
                table: "cartes_eleves",
                columns: new[] { "tenant_id", "eleve_id", "annee_scolaire_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_classes_connues_tenant_id",
                table: "classes_connues",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_commandes_hors_ligne_tenant_id",
                table: "commandes_hors_ligne",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_demandes_documents_tenant_id",
                table: "demandes_documents",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_demandes_documents_tenant_id_statut",
                table: "demandes_documents",
                columns: new[] { "tenant_id", "statut" });

            migrationBuilder.CreateIndex(
                name: "ix_documents_jeton_verification",
                table: "documents",
                column: "jeton_verification",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_documents_tenant_id",
                table: "documents",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_documents_tenant_id_numero",
                table: "documents",
                columns: new[] { "tenant_id", "numero" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_dossiers_archive_tenant_id",
                table: "dossiers_archive",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_dossiers_archive_tenant_id_eleve_id",
                table: "dossiers_archive",
                columns: new[] { "tenant_id", "eleve_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_elements_archive_dossier_archive_id_nature_reference_id",
                table: "elements_archive",
                columns: new[] { "dossier_archive_id", "nature", "reference_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_elements_archive_tenant_id",
                table: "elements_archive",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_eleves_connus_tenant_id",
                table: "eleves_connus",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_outbox_a_publier",
                table: "outbox",
                column: "occurred_at",
                filter: "processed_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_resultats_tenant_id",
                table: "resultats",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_sessions_examen_tenant_id",
                table: "sessions_examen",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_sessions_examen_tenant_id_type_annee",
                table: "sessions_examen",
                columns: new[] { "tenant_id", "type", "annee" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cartes_eleves");

            migrationBuilder.DropTable(
                name: "classes_connues");

            migrationBuilder.DropTable(
                name: "commandes_hors_ligne");

            migrationBuilder.DropTable(
                name: "demandes_documents");

            migrationBuilder.DropTable(
                name: "documents");

            migrationBuilder.DropTable(
                name: "ecoles_actives");

            migrationBuilder.DropTable(
                name: "elements_archive");

            migrationBuilder.DropTable(
                name: "eleves_connus");

            migrationBuilder.DropTable(
                name: "inbox");

            migrationBuilder.DropTable(
                name: "outbox");

            migrationBuilder.DropTable(
                name: "resultats");

            migrationBuilder.DropTable(
                name: "sessions_examen");

            migrationBuilder.DropTable(
                name: "dossiers_archive");

            migrationBuilder.DropTable(
                name: "candidatures");
        }
    }
}
