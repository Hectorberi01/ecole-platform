using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reporting.Infrastructure.Persistence.Migrations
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
                name: "ecoles_groupes",
                columns: table => new
                {
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    groupe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ecoles_groupes", x => x.ecole_id);
                });

            migrationBuilder.CreateTable(
                name: "effectifs_classes",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    cle = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    effectif = table.Column<int>(type: "int", nullable: false),
                    nouveaux = table.Column<int>(type: "int", nullable: false),
                    reinscrits = table.Column<int>(type: "int", nullable: false),
                    arrives_par_transfert = table.Column<int>(type: "int", nullable: false),
                    partis_par_transfert = table.Column<int>(type: "int", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_effectifs_classes", x => new { x.tenant_id, x.cle });
                });

            migrationBuilder.CreateTable(
                name: "encaissements_par_jour",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    cle = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    jour = table.Column<DateOnly>(type: "date", nullable: false),
                    paiements = table.Column<int>(type: "int", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    annule = table.Column<long>(type: "bigint", nullable: false),
                    annule_devise = table.Column<string>(type: "nchar(3)", nullable: false),
                    encaisse = table.Column<long>(type: "bigint", nullable: false),
                    encaisse_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_encaissements_par_jour", x => new { x.tenant_id, x.cle });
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
                name: "masse_salariale_mois",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    cle = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    annee = table.Column<int>(type: "int", nullable: false),
                    mois = table.Column<int>(type: "int", nullable: false),
                    bulletins = table.Column<int>(type: "int", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    masse = table.Column<long>(type: "bigint", nullable: false),
                    masse_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_masse_salariale_mois", x => new { x.tenant_id, x.cle });
                });

            migrationBuilder.CreateTable(
                name: "mouvements_transfert_mois",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    cle = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    annee = table.Column<int>(type: "int", nullable: false),
                    mois = table.Column<int>(type: "int", nullable: false),
                    entrees = table.Column<int>(type: "int", nullable: false),
                    sorties = table.Column<int>(type: "int", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_mouvements_transfert_mois", x => new { x.tenant_id, x.cle });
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
                name: "presences_classe_mois",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    cle = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    annee = table.Column<int>(type: "int", nullable: false),
                    mois = table.Column<int>(type: "int", nullable: false),
                    presents = table.Column<int>(type: "int", nullable: false),
                    absents = table.Column<int>(type: "int", nullable: false),
                    retards = table.Column<int>(type: "int", nullable: false),
                    justifiees = table.Column<int>(type: "int", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_presences_classe_mois", x => new { x.tenant_id, x.cle });
                });

            migrationBuilder.CreateTable(
                name: "reconstructions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    statut = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    demandee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    debut_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    battement = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    fin_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    lus = table.Column<int>(type: "int", nullable: false),
                    traites = table.Column<int>(type: "int", nullable: false),
                    echecs = table.Column<int>(type: "int", nullable: false),
                    erreur = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reconstructions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "resultats_classe_periode",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    cle = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    periode_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    bulletins = table.Column<int>(type: "int", nullable: false),
                    somme_moyennes_centiemes = table.Column<long>(type: "bigint", nullable: false),
                    reussites = table.Column<int>(type: "int", nullable: false),
                    passages = table.Column<int>(type: "int", nullable: false),
                    redoublements = table.Column<int>(type: "int", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_resultats_classe_periode", x => new { x.tenant_id, x.cle });
                });

            migrationBuilder.CreateTable(
                name: "situations_financieres",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    cle = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    a_retard = table.Column<bool>(type: "bit", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    annule = table.Column<long>(type: "bigint", nullable: false),
                    annule_devise = table.Column<string>(type: "nchar(3)", nullable: false),
                    attendu = table.Column<long>(type: "bigint", nullable: false),
                    attendu_devise = table.Column<string>(type: "nchar(3)", nullable: false),
                    paye = table.Column<long>(type: "bigint", nullable: false),
                    paye_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_situations_financieres", x => new { x.tenant_id, x.cle });
                });

            migrationBuilder.CreateIndex(
                name: "ix_commandes_hors_ligne_tenant_id",
                table: "commandes_hors_ligne",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_ecoles_groupes_groupe_id",
                table: "ecoles_groupes",
                column: "groupe_id");

            migrationBuilder.CreateIndex(
                name: "ix_effectifs_classes_tenant_id",
                table: "effectifs_classes",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_encaissements_par_jour_tenant_id",
                table: "encaissements_par_jour",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_masse_salariale_mois_tenant_id",
                table: "masse_salariale_mois",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_mouvements_transfert_mois_tenant_id",
                table: "mouvements_transfert_mois",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_outbox_a_publier",
                table: "outbox",
                column: "occurred_at",
                filter: "processed_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_presences_classe_mois_tenant_id",
                table: "presences_classe_mois",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_reconstructions_statut_demandee_le",
                table: "reconstructions",
                columns: new[] { "statut", "demandee_le" });

            migrationBuilder.CreateIndex(
                name: "ix_resultats_classe_periode_tenant_id",
                table: "resultats_classe_periode",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_situations_financieres_tenant_id",
                table: "situations_financieres",
                column: "tenant_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "commandes_hors_ligne");

            migrationBuilder.DropTable(
                name: "ecoles_actives");

            migrationBuilder.DropTable(
                name: "ecoles_groupes");

            migrationBuilder.DropTable(
                name: "effectifs_classes");

            migrationBuilder.DropTable(
                name: "encaissements_par_jour");

            migrationBuilder.DropTable(
                name: "inbox");

            migrationBuilder.DropTable(
                name: "masse_salariale_mois");

            migrationBuilder.DropTable(
                name: "mouvements_transfert_mois");

            migrationBuilder.DropTable(
                name: "outbox");

            migrationBuilder.DropTable(
                name: "presences_classe_mois");

            migrationBuilder.DropTable(
                name: "reconstructions");

            migrationBuilder.DropTable(
                name: "resultats_classe_periode");

            migrationBuilder.DropTable(
                name: "situations_financieres");
        }
    }
}
