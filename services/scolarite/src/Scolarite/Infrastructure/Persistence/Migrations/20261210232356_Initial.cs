using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scolarite.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ecole");

            migrationBuilder.EnsureSchema(
                name: "global");

            migrationBuilder.CreateTable(
                name: "annees_scolaires",
                schema: "ecole",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    debut = table.Column<DateOnly>(type: "date", nullable: false),
                    fin = table.Column<DateOnly>(type: "date", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    ouverte_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    cloturee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_annees_scolaires", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "classes",
                schema: "ecole",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    annee_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    niveau = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    serie = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    nom = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    capacite = table.Column<int>(type: "int", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_classes", x => x.id);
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
                name: "demandes_transfert",
                schema: "global",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    identite_eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ecole_origine_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_origine_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ecole_accueil_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    meme_groupe = table.Column<bool>(type: "bit", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    demandee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    classe_accueil_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    motif_report = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    dossier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    etat_civil_transmis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    eleve_accueil_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    motif_annulation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_demandes_transfert", x => x.id);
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
                name: "ecoles_connues",
                schema: "global",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    groupe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    nom = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ecoles_connues", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "eleves",
                schema: "ecole",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    identite_eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    matricule = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    photo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    cree_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    date_naissance = table.Column<DateOnly>(type: "date", nullable: false),
                    lieu_naissance = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    prenoms = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    sexe = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    reinscription_proposee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    reinscription_redouble = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_eleves", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identites_eleves",
                schema: "global",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    identifiant = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    creee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identites_eleves", x => x.id);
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
                name: "inscriptions",
                schema: "ecole",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    annee_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    demandee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    validee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    annulee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    transferee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    motif_annulation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inscriptions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "matricule_sequences",
                schema: "ecole",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    annee = table.Column<int>(type: "int", nullable: false),
                    dernier = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_matricule_sequences", x => new { x.tenant_id, x.annee });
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
                name: "tuteurs",
                schema: "ecole",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    prenoms = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    telephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    utilisateur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    contact_urgence_nom = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    contact_urgence_telephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tuteurs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "periodes",
                schema: "ecole",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    numero = table.Column<int>(type: "int", nullable: false),
                    debut = table.Column<DateOnly>(type: "date", nullable: false),
                    fin = table.Column<DateOnly>(type: "date", nullable: false),
                    annee_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_periodes", x => x.id);
                    table.ForeignKey(
                        name: "fk_periodes_annees_scolaires_annee_scolaire_id",
                        column: x => x.annee_scolaire_id,
                        principalSchema: "ecole",
                        principalTable: "annees_scolaires",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "liens_tuteurs",
                schema: "ecole",
                columns: table => new
                {
                    tuteur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    lien = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    contact_principal = table.Column<bool>(type: "bit", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_liens_tuteurs", x => new { x.eleve_id, x.tuteur_id });
                    table.ForeignKey(
                        name: "fk_liens_tuteurs_eleves_eleve_id",
                        column: x => x.eleve_id,
                        principalSchema: "ecole",
                        principalTable: "eleves",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pieces_dossier",
                schema: "ecole",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    libelle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    fichier = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ajoutee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pieces_dossier", x => x.id);
                    table.ForeignKey(
                        name: "fk_pieces_dossier_eleves_eleve_id",
                        column: x => x.eleve_id,
                        principalSchema: "ecole",
                        principalTable: "eleves",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ecoles_frequentees",
                schema: "global",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    arrivee = table.Column<DateOnly>(type: "date", nullable: false),
                    depart = table.Column<DateOnly>(type: "date", nullable: true),
                    identite_eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ecoles_frequentees", x => x.id);
                    table.ForeignKey(
                        name: "fk_ecoles_frequentees_identites_eleves_identite_eleve_id",
                        column: x => x.identite_eleve_id,
                        principalSchema: "global",
                        principalTable: "identites_eleves",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "empreintes_eleves",
                schema: "global",
                columns: table => new
                {
                    empreinte = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    identite_eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_empreintes_eleves", x => new { x.identite_eleve_id, x.empreinte });
                    table.ForeignKey(
                        name: "fk_empreintes_eleves_identites_eleves_identite_eleve_id",
                        column: x => x.identite_eleve_id,
                        principalSchema: "global",
                        principalTable: "identites_eleves",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_annees_scolaires_tenant_id",
                schema: "ecole",
                table: "annees_scolaires",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_annees_scolaires_tenant_id_debut",
                schema: "ecole",
                table: "annees_scolaires",
                columns: new[] { "tenant_id", "debut" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_classes_tenant_id",
                schema: "ecole",
                table: "classes",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_classes_tenant_id_annee_scolaire_id_nom",
                schema: "ecole",
                table: "classes",
                columns: new[] { "tenant_id", "annee_scolaire_id", "nom" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_commandes_hors_ligne_tenant_id",
                table: "commandes_hors_ligne",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_demandes_transfert_ecole_accueil",
                schema: "global",
                table: "demandes_transfert",
                column: "ecole_accueil_id");

            migrationBuilder.CreateIndex(
                name: "ix_demandes_transfert_ecole_origine",
                schema: "global",
                table: "demandes_transfert",
                column: "ecole_origine_id");

            migrationBuilder.CreateIndex(
                name: "ix_demandes_transfert_identite_eleve",
                schema: "global",
                table: "demandes_transfert",
                column: "identite_eleve_id");

            migrationBuilder.CreateIndex(
                name: "ix_ecoles_connues_groupe_id",
                schema: "global",
                table: "ecoles_connues",
                column: "groupe_id");

            migrationBuilder.CreateIndex(
                name: "ix_ecoles_frequentees_ecole_eleve",
                schema: "global",
                table: "ecoles_frequentees",
                columns: new[] { "ecole_id", "eleve_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ecoles_frequentees_identite_eleve_id",
                schema: "global",
                table: "ecoles_frequentees",
                column: "identite_eleve_id");

            migrationBuilder.CreateIndex(
                name: "ix_eleves_identite_eleve_id",
                schema: "ecole",
                table: "eleves",
                column: "identite_eleve_id");

            migrationBuilder.CreateIndex(
                name: "ix_eleves_tenant_id",
                schema: "ecole",
                table: "eleves",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_eleves_tenant_id_matricule",
                schema: "ecole",
                table: "eleves",
                columns: new[] { "tenant_id", "matricule" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_empreintes_eleves_empreinte",
                schema: "global",
                table: "empreintes_eleves",
                column: "empreinte");

            migrationBuilder.CreateIndex(
                name: "ix_identites_eleves_identifiant",
                schema: "global",
                table: "identites_eleves",
                column: "identifiant",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_inscriptions_classe_id",
                schema: "ecole",
                table: "inscriptions",
                column: "classe_id");

            migrationBuilder.CreateIndex(
                name: "ix_inscriptions_eleve_id_annee_scolaire_id",
                schema: "ecole",
                table: "inscriptions",
                columns: new[] { "eleve_id", "annee_scolaire_id" },
                unique: true,
                filter: "statut <> 'Annulee'");

            migrationBuilder.CreateIndex(
                name: "ix_inscriptions_tenant_id",
                schema: "ecole",
                table: "inscriptions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_liens_tuteurs_tenant_id",
                schema: "ecole",
                table: "liens_tuteurs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_liens_tuteurs_tuteur_id",
                schema: "ecole",
                table: "liens_tuteurs",
                column: "tuteur_id");

            migrationBuilder.CreateIndex(
                name: "ix_matricule_sequences_tenant_id",
                schema: "ecole",
                table: "matricule_sequences",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_outbox_a_publier",
                table: "outbox",
                column: "occurred_at",
                filter: "processed_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_periodes_annee_scolaire_id",
                schema: "ecole",
                table: "periodes",
                column: "annee_scolaire_id");

            migrationBuilder.CreateIndex(
                name: "ix_periodes_tenant_id",
                schema: "ecole",
                table: "periodes",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_pieces_dossier_eleve_id",
                schema: "ecole",
                table: "pieces_dossier",
                column: "eleve_id");

            migrationBuilder.CreateIndex(
                name: "ix_pieces_dossier_tenant_id",
                schema: "ecole",
                table: "pieces_dossier",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_tuteurs_tenant_id",
                schema: "ecole",
                table: "tuteurs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_tuteurs_tenant_id_telephone",
                schema: "ecole",
                table: "tuteurs",
                columns: new[] { "tenant_id", "telephone" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tuteurs_tenant_id_utilisateur_id",
                schema: "ecole",
                table: "tuteurs",
                columns: new[] { "tenant_id", "utilisateur_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "classes",
                schema: "ecole");

            migrationBuilder.DropTable(
                name: "commandes_hors_ligne");

            migrationBuilder.DropTable(
                name: "demandes_transfert",
                schema: "global");

            migrationBuilder.DropTable(
                name: "ecoles_actives");

            migrationBuilder.DropTable(
                name: "ecoles_connues",
                schema: "global");

            migrationBuilder.DropTable(
                name: "ecoles_frequentees",
                schema: "global");

            migrationBuilder.DropTable(
                name: "empreintes_eleves",
                schema: "global");

            migrationBuilder.DropTable(
                name: "inbox");

            migrationBuilder.DropTable(
                name: "inscriptions",
                schema: "ecole");

            migrationBuilder.DropTable(
                name: "liens_tuteurs",
                schema: "ecole");

            migrationBuilder.DropTable(
                name: "matricule_sequences",
                schema: "ecole");

            migrationBuilder.DropTable(
                name: "outbox");

            migrationBuilder.DropTable(
                name: "periodes",
                schema: "ecole");

            migrationBuilder.DropTable(
                name: "pieces_dossier",
                schema: "ecole");

            migrationBuilder.DropTable(
                name: "tuteurs",
                schema: "ecole");

            migrationBuilder.DropTable(
                name: "identites_eleves",
                schema: "global");

            migrationBuilder.DropTable(
                name: "annees_scolaires",
                schema: "ecole");

            migrationBuilder.DropTable(
                name: "eleves",
                schema: "ecole");
        }
    }
}
