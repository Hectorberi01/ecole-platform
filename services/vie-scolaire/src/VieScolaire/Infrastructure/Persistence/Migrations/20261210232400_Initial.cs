using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VieScolaire.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "absences",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    seance_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    motif_refus = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    justificatif_motif = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    justificatif_piece = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_absences", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "affectations",
                columns: table => new
                {
                    affectation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    employe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    utilisateur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    matiere = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_affectations", x => x.affectation_id);
                });

            migrationBuilder.CreateTable(
                name: "cahier_textes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    matiere = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    seance_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    enseignant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    contenu = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cahier_textes", x => x.id);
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
                name: "eleves_classes",
                columns: table => new
                {
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_eleves_classes", x => x.eleve_id);
                });

            migrationBuilder.CreateTable(
                name: "emplois_du_temps",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    annee_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    publie_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_emplois_du_temps", x => x.id);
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
                name: "incidents",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    gravite = table.Column<int>(type: "int", nullable: false),
                    signale_par_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    eleves = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_incidents", x => x.id);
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
                name: "sanctions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    incident_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    duree_jours = table.Column<int>(type: "int", nullable: true),
                    debut = table.Column<DateOnly>(type: "date", nullable: false),
                    prononcee_par_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    motif_annulation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sanctions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "seances",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    matiere = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    enseignant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    motif_annulation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    debut = table.Column<TimeOnly>(type: "time", nullable: false),
                    fin = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_seances", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "devoirs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    consigne = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    remise = table.Column<DateOnly>(type: "date", nullable: false),
                    entree_cahier_de_textes_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_devoirs", x => x.id);
                    table.ForeignKey(
                        name: "fk_devoirs_cahier_textes_entree_cahier_de_textes_id",
                        column: x => x.entree_cahier_de_textes_id,
                        principalTable: "cahier_textes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "creneaux",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    jour = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    matiere = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    enseignant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    salle = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    emploi_du_temps_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    debut = table.Column<TimeOnly>(type: "time", nullable: false),
                    fin = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_creneaux", x => x.id);
                    table.ForeignKey(
                        name: "fk_creneaux_emplois_du_temps_emploi_du_temps_id",
                        column: x => x.emploi_du_temps_id,
                        principalTable: "emplois_du_temps",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "appels",
                columns: table => new
                {
                    seance_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    auteur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    fait_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    valide_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    appel_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_appels", x => x.seance_id);
                    table.ForeignKey(
                        name: "fk_appels_seances_id",
                        column: x => x.seance_id,
                        principalTable: "seances",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "presences",
                columns: table => new
                {
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    seance_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    etat = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    minutes_retard = table.Column<int>(type: "int", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_presences", x => new { x.seance_id, x.eleve_id });
                    table.ForeignKey(
                        name: "fk_presences_appels_seance_id",
                        column: x => x.seance_id,
                        principalTable: "appels",
                        principalColumn: "seance_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_absences_seance_eleve_id",
                table: "absences",
                columns: new[] { "seance_id", "eleve_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_absences_tenant_id",
                table: "absences",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_absences_tenant_id_date",
                table: "absences",
                columns: new[] { "tenant_id", "date" });

            migrationBuilder.CreateIndex(
                name: "ix_absences_tenant_id_eleve_id",
                table: "absences",
                columns: new[] { "tenant_id", "eleve_id" });

            migrationBuilder.CreateIndex(
                name: "ix_affectations_tenant_id",
                table: "affectations",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_affectations_utilisateur_id",
                table: "affectations",
                column: "utilisateur_id");

            migrationBuilder.CreateIndex(
                name: "ix_appels_tenant_id",
                table: "appels",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_cahier_textes_tenant_id",
                table: "cahier_textes",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_cahier_textes_tenant_id_classe_id_date",
                table: "cahier_textes",
                columns: new[] { "tenant_id", "classe_id", "date" });

            migrationBuilder.CreateIndex(
                name: "ix_commandes_hors_ligne_tenant_id",
                table: "commandes_hors_ligne",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_creneaux_emploi_du_temps_id",
                table: "creneaux",
                column: "emploi_du_temps_id");

            migrationBuilder.CreateIndex(
                name: "ix_creneaux_enseignant_id",
                table: "creneaux",
                column: "enseignant_id");

            migrationBuilder.CreateIndex(
                name: "ix_creneaux_tenant_id",
                table: "creneaux",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_devoirs_entree_cahier_de_textes_id",
                table: "devoirs",
                column: "entree_cahier_de_textes_id");

            migrationBuilder.CreateIndex(
                name: "ix_devoirs_tenant_id",
                table: "devoirs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_eleves_classes_classe_id",
                table: "eleves_classes",
                column: "classe_id");

            migrationBuilder.CreateIndex(
                name: "ix_eleves_classes_tenant_id",
                table: "eleves_classes",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_emplois_du_temps_tenant_id",
                table: "emplois_du_temps",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_emplois_du_temps_tenant_id_classe_id_annee_scolaire_id",
                table: "emplois_du_temps",
                columns: new[] { "tenant_id", "classe_id", "annee_scolaire_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_incidents_tenant_id",
                table: "incidents",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_incidents_tenant_id_date",
                table: "incidents",
                columns: new[] { "tenant_id", "date" });

            migrationBuilder.CreateIndex(
                name: "ix_outbox_a_publier",
                table: "outbox",
                column: "occurred_at",
                filter: "processed_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_presences_tenant_id",
                table: "presences",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_sanctions_tenant_id",
                table: "sanctions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_sanctions_tenant_id_eleve_id",
                table: "sanctions",
                columns: new[] { "tenant_id", "eleve_id" });

            migrationBuilder.CreateIndex(
                name: "ix_seances_tenant_id",
                table: "seances",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_seances_tenant_id_classe_id_date",
                table: "seances",
                columns: new[] { "tenant_id", "classe_id", "date" });

            migrationBuilder.CreateIndex(
                name: "ix_seances_tenant_id_date",
                table: "seances",
                columns: new[] { "tenant_id", "date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "absences");

            migrationBuilder.DropTable(
                name: "affectations");

            migrationBuilder.DropTable(
                name: "commandes_hors_ligne");

            migrationBuilder.DropTable(
                name: "creneaux");

            migrationBuilder.DropTable(
                name: "devoirs");

            migrationBuilder.DropTable(
                name: "ecoles_actives");

            migrationBuilder.DropTable(
                name: "eleves_classes");

            migrationBuilder.DropTable(
                name: "inbox");

            migrationBuilder.DropTable(
                name: "incidents");

            migrationBuilder.DropTable(
                name: "outbox");

            migrationBuilder.DropTable(
                name: "presences");

            migrationBuilder.DropTable(
                name: "sanctions");

            migrationBuilder.DropTable(
                name: "emplois_du_temps");

            migrationBuilder.DropTable(
                name: "cahier_textes");

            migrationBuilder.DropTable(
                name: "appels");

            migrationBuilder.DropTable(
                name: "seances");
        }
    }
}
