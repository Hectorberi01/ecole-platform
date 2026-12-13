using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rh.Infrastructure.Persistence.Migrations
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
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    enseignant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    matiere = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    annee_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    est_retiree = table.Column<bool>(type: "bit", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_affectations", x => x.id);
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
                name: "conges",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    employe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    debut = table.Column<DateOnly>(type: "date", nullable: false),
                    fin = table.Column<DateOnly>(type: "date", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_conges", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "contrats",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    employe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    salaire = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    taux_horaire = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    debut = table.Column<DateOnly>(type: "date", nullable: false),
                    fin = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contrats", x => x.id);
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
                name: "employes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    prenoms = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    utilisateur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    date_embauche = table.Column<DateOnly>(type: "date", nullable: false),
                    date_sortie = table.Column<DateOnly>(type: "date", nullable: true),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "feuilles_heures",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    employe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    motif_rejet = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    annee = table.Column<int>(type: "int", nullable: false),
                    mois = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_feuilles_heures", x => x.id);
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
                name: "periodes_paie",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    plafond_avance = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    annee = table.Column<int>(type: "int", nullable: false),
                    mois = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_periodes_paie", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "postes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    debut = table.Column<DateOnly>(type: "date", nullable: false),
                    fin = table.Column<DateOnly>(type: "date", nullable: true),
                    employe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_postes", x => x.id);
                    table.ForeignKey(
                        name: "fk_postes_employes_employe_id",
                        column: x => x.employe_id,
                        principalTable: "employes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "lignes_heures",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    seance_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    minutes = table.Column<int>(type: "int", nullable: false),
                    feuille_d_heures_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lignes_heures", x => x.id);
                    table.ForeignKey(
                        name: "fk_lignes_heures_feuilles_heures_feuille_d_heures_id",
                        column: x => x.feuille_d_heures_id,
                        principalTable: "feuilles_heures",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "bulletins_paie",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    employe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    salaire_base = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    periode_de_paie_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bulletins_paie", x => x.id);
                    table.ForeignKey(
                        name: "fk_bulletins_paie_periodes_paie_periode_de_paie_id",
                        column: x => x.periode_de_paie_id,
                        principalTable: "periodes_paie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "avances",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    montant = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    versee = table.Column<DateOnly>(type: "date", nullable: false),
                    bulletin_de_paie_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_avances", x => x.id);
                    table.ForeignKey(
                        name: "fk_avances_bulletins_paie_bulletin_de_paie_id",
                        column: x => x.bulletin_de_paie_id,
                        principalTable: "bulletins_paie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "primes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    libelle = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    montant = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    bulletin_de_paie_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_primes", x => x.id);
                    table.ForeignKey(
                        name: "fk_primes_bulletins_paie_bulletin_de_paie_id",
                        column: x => x.bulletin_de_paie_id,
                        principalTable: "bulletins_paie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "retenues",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    libelle = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    montant = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    bulletin_de_paie_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_retenues", x => x.id);
                    table.ForeignKey(
                        name: "fk_retenues_bulletins_paie_bulletin_de_paie_id",
                        column: x => x.bulletin_de_paie_id,
                        principalTable: "bulletins_paie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_affectations_tenant_id",
                table: "affectations",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_affectations_tenant_id_classe_id",
                table: "affectations",
                columns: new[] { "tenant_id", "classe_id" });

            migrationBuilder.CreateIndex(
                name: "ix_affectations_tenant_id_enseignant",
                table: "affectations",
                columns: new[] { "tenant_id", "enseignant_id" });

            migrationBuilder.CreateIndex(
                name: "ix_avances_bulletin_de_paie_id",
                table: "avances",
                column: "bulletin_de_paie_id");

            migrationBuilder.CreateIndex(
                name: "ix_avances_tenant_id",
                table: "avances",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_bulletins_paie_employe",
                table: "bulletins_paie",
                column: "employe_id");

            migrationBuilder.CreateIndex(
                name: "ix_bulletins_paie_periode_de_paie_id",
                table: "bulletins_paie",
                column: "periode_de_paie_id");

            migrationBuilder.CreateIndex(
                name: "ix_bulletins_paie_tenant_id",
                table: "bulletins_paie",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_commandes_hors_ligne_tenant_id",
                table: "commandes_hors_ligne",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_conges_tenant_id",
                table: "conges",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_conges_tenant_id_employe",
                table: "conges",
                columns: new[] { "tenant_id", "employe_id" });

            migrationBuilder.CreateIndex(
                name: "ix_contrats_tenant_id",
                table: "contrats",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_contrats_tenant_id_employe",
                table: "contrats",
                columns: new[] { "tenant_id", "employe_id" },
                unique: true,
                filter: "statut = 'EnCours'");

            migrationBuilder.CreateIndex(
                name: "ix_employes_tenant_id",
                table: "employes",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_employes_tenant_id_utilisateur_id",
                table: "employes",
                columns: new[] { "tenant_id", "utilisateur_id" },
                unique: true,
                filter: "utilisateur_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_feuilles_heures_tenant_id",
                table: "feuilles_heures",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_lignes_heures_feuille_d_heures_id",
                table: "lignes_heures",
                column: "feuille_d_heures_id");

            migrationBuilder.CreateIndex(
                name: "ix_lignes_heures_seance_id",
                table: "lignes_heures",
                column: "seance_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_lignes_heures_tenant_id",
                table: "lignes_heures",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_outbox_a_publier",
                table: "outbox",
                column: "occurred_at",
                filter: "processed_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_periodes_paie_tenant_id",
                table: "periodes_paie",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_postes_employe_id",
                table: "postes",
                column: "employe_id");

            migrationBuilder.CreateIndex(
                name: "ix_postes_tenant_id",
                table: "postes",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_primes_bulletin_de_paie_id",
                table: "primes",
                column: "bulletin_de_paie_id");

            migrationBuilder.CreateIndex(
                name: "ix_primes_tenant_id",
                table: "primes",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_retenues_bulletin_de_paie_id",
                table: "retenues",
                column: "bulletin_de_paie_id");

            migrationBuilder.CreateIndex(
                name: "ix_retenues_tenant_id",
                table: "retenues",
                column: "tenant_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "affectations");

            migrationBuilder.DropTable(
                name: "avances");

            migrationBuilder.DropTable(
                name: "commandes_hors_ligne");

            migrationBuilder.DropTable(
                name: "conges");

            migrationBuilder.DropTable(
                name: "contrats");

            migrationBuilder.DropTable(
                name: "ecoles_actives");

            migrationBuilder.DropTable(
                name: "inbox");

            migrationBuilder.DropTable(
                name: "lignes_heures");

            migrationBuilder.DropTable(
                name: "outbox");

            migrationBuilder.DropTable(
                name: "postes");

            migrationBuilder.DropTable(
                name: "primes");

            migrationBuilder.DropTable(
                name: "retenues");

            migrationBuilder.DropTable(
                name: "feuilles_heures");

            migrationBuilder.DropTable(
                name: "employes");

            migrationBuilder.DropTable(
                name: "bulletins_paie");

            migrationBuilder.DropTable(
                name: "periodes_paie");
        }
    }
}
