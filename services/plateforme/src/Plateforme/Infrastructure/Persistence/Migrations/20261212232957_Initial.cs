using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Plateforme.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "abonnements",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    offre_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    quota_sms_mensuel = table.Column<int>(type: "int", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    periode_facturee = table.Column<DateOnly>(type: "date", nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    debut = table.Column<DateOnly>(type: "date", nullable: false),
                    fin = table.Column<DateOnly>(type: "date", nullable: false),
                    prix_par_eleve = table.Column<long>(type: "bigint", nullable: false),
                    prix_par_eleve_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_abonnements", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "acces_assistance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    agent_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ticket_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    motif = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    debut = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    fin = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_acces_assistance", x => x.id);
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
                name: "ecoles_clientes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    creee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    provisionnee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    fin_essai = table.Column<DateOnly>(type: "date", nullable: true),
                    motif = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    groupe_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    ville = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    pays = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ecoles_clientes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "effectifs_factures",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    annee_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ouvert_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    eleves = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    retires = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_effectifs_factures", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "factures_saas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    numero = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    emise_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    echeance = table.Column<DateOnly>(type: "date", nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    paye = table.Column<long>(type: "bigint", nullable: false),
                    paye_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_factures_saas", x => x.id);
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
                name: "offres",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    quota_sms_mensuel = table.Column<int>(type: "int", nullable: false),
                    est_proposee = table.Column<bool>(type: "bit", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    prix_par_eleve = table.Column<long>(type: "bigint", nullable: false),
                    prix_par_eleve_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_offres", x => x.id);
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
                name: "portefeuilles_sms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    solde = table.Column<int>(type: "int", nullable: false),
                    seuil_alerte = table.Column<int>(type: "int", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_portefeuilles_sms", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tickets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    sujet = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    ouvert_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tickets", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "contacts_ecole",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    fonction = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    telephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contacts_ecole", x => x.id);
                    table.ForeignKey(
                        name: "fk_contacts_ecole_ecoles_clientes_ecole_cliente_id",
                        column: x => x.ecole_id,
                        principalTable: "ecoles_clientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "avoirs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    motif = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    accorde_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    facture_saas_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    montant = table.Column<long>(type: "bigint", nullable: false),
                    montant_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_avoirs", x => x.id);
                    table.ForeignKey(
                        name: "fk_avoirs_factures_saas_facture_saas_id",
                        column: x => x.facture_saas_id,
                        principalTable: "factures_saas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "lignes_facture",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    libelle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    quantite = table.Column<int>(type: "int", nullable: false),
                    facture_saas_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    prix_unitaire = table.Column<long>(type: "bigint", nullable: false),
                    prix_unitaire_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lignes_facture", x => x.id);
                    table.ForeignKey(
                        name: "fk_lignes_facture_factures_saas_facture_saas_id",
                        column: x => x.facture_saas_id,
                        principalTable: "factures_saas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "achats_sms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    credits = table.Column<int>(type: "int", nullable: false),
                    achete_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    portefeuille_sms_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    prix = table.Column<long>(type: "bigint", nullable: false),
                    prix_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_achats_sms", x => x.id);
                    table.ForeignKey(
                        name: "fk_achats_sms_portefeuilles_sms_portefeuille_sms_id",
                        column: x => x.portefeuille_sms_id,
                        principalTable: "portefeuilles_sms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "debits_sms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    credits = table.Column<int>(type: "int", nullable: false),
                    reference = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    debite_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    portefeuille_sms_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_debits_sms", x => x.id);
                    table.ForeignKey(
                        name: "fk_debits_sms_portefeuilles_sms_portefeuille_sms_id",
                        column: x => x.portefeuille_sms_id,
                        principalTable: "portefeuilles_sms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "messages_tickets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    auteur = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    de_l_equipe_support = table.Column<bool>(type: "bit", nullable: false),
                    texte = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    ecrit_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ticket_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_messages_tickets", x => x.id);
                    table.ForeignKey(
                        name: "fk_messages_tickets_tickets_ticket_support_id",
                        column: x => x.ticket_id,
                        principalTable: "tickets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_abonnements_ecole",
                table: "abonnements",
                column: "ecole_id",
                unique: true,
                filter: "statut <> 'Resilie'");

            migrationBuilder.CreateIndex(
                name: "ix_abonnements_offre",
                table: "abonnements",
                column: "offre_id");

            migrationBuilder.CreateIndex(
                name: "ix_acces_assistance_ecole",
                table: "acces_assistance",
                column: "ecole_id");

            migrationBuilder.CreateIndex(
                name: "ix_achats_sms_portefeuille_sms_id",
                table: "achats_sms",
                column: "portefeuille_sms_id");

            migrationBuilder.CreateIndex(
                name: "ix_avoirs_facture_saas_id",
                table: "avoirs",
                column: "facture_saas_id");

            migrationBuilder.CreateIndex(
                name: "ix_commandes_hors_ligne_tenant_id",
                table: "commandes_hors_ligne",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_contacts_ecole_ecole_cliente_id",
                table: "contacts_ecole",
                column: "ecole_id");

            migrationBuilder.CreateIndex(
                name: "ix_debits_sms_debite_le",
                table: "debits_sms",
                column: "debite_le");

            migrationBuilder.CreateIndex(
                name: "ix_debits_sms_portefeuille_sms_id",
                table: "debits_sms",
                column: "portefeuille_sms_id");

            migrationBuilder.CreateIndex(
                name: "ix_debits_sms_reference",
                table: "debits_sms",
                column: "reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ecoles_clientes_nom",
                table: "ecoles_clientes",
                column: "nom");

            migrationBuilder.CreateIndex(
                name: "ix_effectifs_factures_ecole_annee_scolaire_id",
                table: "effectifs_factures",
                columns: new[] { "ecole_id", "annee_scolaire_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_factures_saas_ecole_statut",
                table: "factures_saas",
                columns: new[] { "ecole_id", "statut" });

            migrationBuilder.CreateIndex(
                name: "ix_factures_saas_numero",
                table: "factures_saas",
                column: "numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_lignes_facture_facture_saas_id",
                table: "lignes_facture",
                column: "facture_saas_id");

            migrationBuilder.CreateIndex(
                name: "ix_messages_tickets_ticket_id",
                table: "messages_tickets",
                column: "ticket_id");

            migrationBuilder.CreateIndex(
                name: "ix_offres_nom",
                table: "offres",
                column: "nom",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_outbox_a_publier",
                table: "outbox",
                column: "occurred_at",
                filter: "processed_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_portefeuilles_sms_ecole",
                table: "portefeuilles_sms",
                column: "ecole_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tickets_ecole_statut",
                table: "tickets",
                columns: new[] { "ecole_id", "statut" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "abonnements");

            migrationBuilder.DropTable(
                name: "acces_assistance");

            migrationBuilder.DropTable(
                name: "achats_sms");

            migrationBuilder.DropTable(
                name: "avoirs");

            migrationBuilder.DropTable(
                name: "commandes_hors_ligne");

            migrationBuilder.DropTable(
                name: "contacts_ecole");

            migrationBuilder.DropTable(
                name: "debits_sms");

            migrationBuilder.DropTable(
                name: "ecoles_actives");

            migrationBuilder.DropTable(
                name: "effectifs_factures");

            migrationBuilder.DropTable(
                name: "inbox");

            migrationBuilder.DropTable(
                name: "lignes_facture");

            migrationBuilder.DropTable(
                name: "messages_tickets");

            migrationBuilder.DropTable(
                name: "offres");

            migrationBuilder.DropTable(
                name: "outbox");

            migrationBuilder.DropTable(
                name: "ecoles_clientes");

            migrationBuilder.DropTable(
                name: "portefeuilles_sms");

            migrationBuilder.DropTable(
                name: "factures_saas");

            migrationBuilder.DropTable(
                name: "tickets");
        }
    }
}
