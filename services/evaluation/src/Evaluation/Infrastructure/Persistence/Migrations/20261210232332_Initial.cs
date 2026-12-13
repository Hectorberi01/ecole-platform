using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evaluation.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "affectations",
                columns: table => new
                {
                    affectation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                name: "bulletins",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    periode_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    moyenne_generale = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    appreciation_generale = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    valide_par_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    pdf = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    rang_effectif = table.Column<int>(type: "int", nullable: true),
                    rang_ex_aequo = table.Column<bool>(type: "bit", nullable: true),
                    rang = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bulletins", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "bulletins_recus",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    periode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    moyenne_generale = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    scan = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    pris_en_compte = table.Column<bool>(type: "bit", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    ecole_origine_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ecole_origine = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bulletins_recus", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "classes_locales",
                columns: table => new
                {
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    annee_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    niveau = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    serie = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_classes_locales", x => x.classe_id);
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
                name: "conseils_classe",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    periode_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    fin_d_annee = table.Column<bool>(type: "bit", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_conseils_classe", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "demandes_modification",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    evaluation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    motif = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    demandeur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    decideur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    ancienne_bareme = table.Column<int>(type: "int", nullable: true),
                    ancienne = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    nouvelle_bareme = table.Column<int>(type: "int", nullable: true),
                    nouvelle = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_demandes_modification", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "departs_transfert",
                columns: table => new
                {
                    demande_transfert_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ecole_origine_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_origine_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_departs_transfert", x => x.demande_transfert_id);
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
                name: "eleves_classe",
                columns: table => new
                {
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_eleves_classe", x => new { x.classe_id, x.eleve_id });
                });

            migrationBuilder.CreateTable(
                name: "evaluations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    matiere = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    periode_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    bareme = table.Column<int>(type: "int", nullable: false),
                    enseignant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    est_publiee = table.Column<bool>(type: "bit", nullable: false),
                    est_verrouillee = table.Column<bool>(type: "bit", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_evaluations", x => x.id);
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
                name: "plans_evaluation",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    annee_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    niveau = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    serie = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    poids_compositions = table.Column<int>(type: "int", nullable: false),
                    poids_devoirs = table.Column<int>(type: "int", nullable: false),
                    poids_interrogations = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_plans_evaluation", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lignes_bulletin",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    matiere = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    libelle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    coefficient = table.Column<int>(type: "int", nullable: false),
                    moyenne = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    appreciation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    bulletin_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    rang_effectif = table.Column<int>(type: "int", nullable: true),
                    rang_ex_aequo = table.Column<bool>(type: "bit", nullable: true),
                    rang = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lignes_bulletin", x => x.id);
                    table.ForeignKey(
                        name: "fk_lignes_bulletin_bulletins_bulletin_id",
                        column: x => x.bulletin_id,
                        principalTable: "bulletins",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "lignes_bulletins_recus",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    matiere = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    coefficient = table.Column<int>(type: "int", nullable: true),
                    moyenne = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    bulletin_recu_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lignes_bulletins_recus", x => x.id);
                    table.ForeignKey(
                        name: "fk_lignes_bulletins_recus_bulletins_recus_bulletin_recu_id",
                        column: x => x.bulletin_recu_id,
                        principalTable: "bulletins_recus",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "decisions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    commentaire = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    conseil_de_classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_decisions", x => x.id);
                    table.ForeignKey(
                        name: "fk_decisions_conseils_classe_conseil_de_classe_id",
                        column: x => x.conseil_de_classe_id,
                        principalTable: "conseils_classe",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "notes",
                columns: table => new
                {
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    evaluation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    etat = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    note_bareme = table.Column<int>(type: "int", nullable: true),
                    note = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notes", x => new { x.evaluation_id, x.eleve_id });
                    table.ForeignKey(
                        name: "fk_notes_evaluations_evaluation_id",
                        column: x => x.evaluation_id,
                        principalTable: "evaluations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "matieres_coefficients",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    matiere = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    libelle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    coefficient = table.Column<int>(type: "int", nullable: false),
                    plan_evaluation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_matieres_coefficients", x => x.id);
                    table.ForeignKey(
                        name: "fk_matieres_coefficients_plans_evaluation_plan_evaluation_id",
                        column: x => x.plan_evaluation_id,
                        principalTable: "plans_evaluation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "notes_historique",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    auteur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    modifiee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ancienne = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    nouvelle = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    evaluation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notes_historique", x => x.id);
                    table.ForeignKey(
                        name: "fk_notes_historique_notes_evaluation_id_eleve_id",
                        columns: x => new { x.evaluation_id, x.eleve_id },
                        principalTable: "notes",
                        principalColumns: new[] { "evaluation_id", "eleve_id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_affectations_tenant_id",
                table: "affectations",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_affectations_utilisateur_id_classe_id",
                table: "affectations",
                columns: new[] { "utilisateur_id", "classe_id" });

            migrationBuilder.CreateIndex(
                name: "ix_bulletins_tenant_id",
                table: "bulletins",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_bulletins_tenant_id_classe_id_periode_id",
                table: "bulletins",
                columns: new[] { "tenant_id", "classe_id", "periode_id" });

            migrationBuilder.CreateIndex(
                name: "ix_bulletins_tenant_id_eleve_id_periode_id",
                table: "bulletins",
                columns: new[] { "tenant_id", "eleve_id", "periode_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_bulletins_recus_tenant_id",
                table: "bulletins_recus",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_bulletins_recus_tenant_id_eleve_id",
                table: "bulletins_recus",
                columns: new[] { "tenant_id", "eleve_id" });

            migrationBuilder.CreateIndex(
                name: "ix_classes_locales_tenant_id",
                table: "classes_locales",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_commandes_hors_ligne_tenant_id",
                table: "commandes_hors_ligne",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_conseils_classe_tenant_id",
                table: "conseils_classe",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_conseils_classe_tenant_id_classe_id_periode_id",
                table: "conseils_classe",
                columns: new[] { "tenant_id", "classe_id", "periode_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_decisions_conseil_de_classe_id",
                table: "decisions",
                column: "conseil_de_classe_id");

            migrationBuilder.CreateIndex(
                name: "ix_decisions_tenant_id",
                table: "decisions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_demandes_modification_tenant_id",
                table: "demandes_modification",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_demandes_modification_tenant_id_statut",
                table: "demandes_modification",
                columns: new[] { "tenant_id", "statut" });

            migrationBuilder.CreateIndex(
                name: "ix_eleves_classe_tenant_id",
                table: "eleves_classe",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_evaluations_tenant_id",
                table: "evaluations",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_evaluations_tenant_id_classe_id_periode_id",
                table: "evaluations",
                columns: new[] { "tenant_id", "classe_id", "periode_id" });

            migrationBuilder.CreateIndex(
                name: "ix_lignes_bulletin_bulletin_id",
                table: "lignes_bulletin",
                column: "bulletin_id");

            migrationBuilder.CreateIndex(
                name: "ix_lignes_bulletin_tenant_id",
                table: "lignes_bulletin",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_lignes_bulletins_recus_bulletin_recu_id",
                table: "lignes_bulletins_recus",
                column: "bulletin_recu_id");

            migrationBuilder.CreateIndex(
                name: "ix_lignes_bulletins_recus_tenant_id",
                table: "lignes_bulletins_recus",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_matieres_coefficients_plan_evaluation_id",
                table: "matieres_coefficients",
                column: "plan_evaluation_id");

            migrationBuilder.CreateIndex(
                name: "ix_matieres_coefficients_tenant_id",
                table: "matieres_coefficients",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_notes_eleve_id",
                table: "notes",
                column: "eleve_id");

            migrationBuilder.CreateIndex(
                name: "ix_notes_tenant_id",
                table: "notes",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_notes_historique_evaluation_id_eleve_id",
                table: "notes_historique",
                columns: new[] { "evaluation_id", "eleve_id" });

            migrationBuilder.CreateIndex(
                name: "ix_notes_historique_tenant_id",
                table: "notes_historique",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_outbox_a_publier",
                table: "outbox",
                column: "occurred_at",
                filter: "processed_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_plans_evaluation_tenant_id",
                table: "plans_evaluation",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_plans_evaluation_tenant_id_annee_scolaire_id_niveau_serie",
                table: "plans_evaluation",
                columns: new[] { "tenant_id", "annee_scolaire_id", "niveau", "serie" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "affectations");

            migrationBuilder.DropTable(
                name: "classes_locales");

            migrationBuilder.DropTable(
                name: "commandes_hors_ligne");

            migrationBuilder.DropTable(
                name: "decisions");

            migrationBuilder.DropTable(
                name: "demandes_modification");

            migrationBuilder.DropTable(
                name: "departs_transfert");

            migrationBuilder.DropTable(
                name: "ecoles_actives");

            migrationBuilder.DropTable(
                name: "eleves_classe");

            migrationBuilder.DropTable(
                name: "inbox");

            migrationBuilder.DropTable(
                name: "lignes_bulletin");

            migrationBuilder.DropTable(
                name: "lignes_bulletins_recus");

            migrationBuilder.DropTable(
                name: "matieres_coefficients");

            migrationBuilder.DropTable(
                name: "notes_historique");

            migrationBuilder.DropTable(
                name: "outbox");

            migrationBuilder.DropTable(
                name: "conseils_classe");

            migrationBuilder.DropTable(
                name: "bulletins");

            migrationBuilder.DropTable(
                name: "bulletins_recus");

            migrationBuilder.DropTable(
                name: "plans_evaluation");

            migrationBuilder.DropTable(
                name: "notes");

            migrationBuilder.DropTable(
                name: "evaluations");
        }
    }
}
