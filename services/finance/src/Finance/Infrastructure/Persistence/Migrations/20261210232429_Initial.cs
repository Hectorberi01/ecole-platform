using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "annees_connues",
                columns: table => new
                {
                    annee_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    debuts_periodes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_annees_connues", x => x.annee_scolaire_id);
                });

            migrationBuilder.CreateTable(
                name: "budgets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    annee_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    consomme = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    depenses = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    plafonds = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_budgets", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "classes_connues",
                columns: table => new
                {
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    annee_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    niveau = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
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
                name: "comptes_eleves",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    matricule = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ouvert_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    nom_complet = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    solde = table.Column<long>(type: "bigint", nullable: false),
                    solde_devise = table.Column<string>(type: "nchar(3)", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_comptes_eleves", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "depenses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    categorie = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    libelle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    fournisseur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    justificatif = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    montant = table.Column<long>(type: "bigint", nullable: false),
                    montant_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_depenses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "echeanciers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    annee_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    inscription_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_echeanciers", x => x.id);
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
                columns: table => new
                {
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ecoles_connues", x => x.ecole_id);
                });

            migrationBuilder.CreateTable(
                name: "ecritures",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    libelle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    reference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ecritures", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fournisseurs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    telephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fournisseurs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "grilles_tarifaires",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    annee_scolaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    niveau = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    publiee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_grilles_tarifaires", x => x.id);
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
                name: "inscriptions_connues",
                columns: table => new
                {
                    inscription_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    classe_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inscriptions_connues", x => x.inscription_id);
                });

            migrationBuilder.CreateTable(
                name: "liens_tuteurs",
                columns: table => new
                {
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tuteur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_liens_tuteurs", x => new { x.eleve_id, x.tuteur_id });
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
                name: "paiements",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    echeancier_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    mode = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    initie_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    session_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    operateur = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    numero_payeur = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    reference_operateur = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    montant = table.Column<long>(type: "bigint", nullable: false),
                    montant_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_paiements", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sessions_caisse",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    poste = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    caissier_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    ouverte_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    cloturee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ecart = table.Column<long>(type: "bigint", nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    fond_initial = table.Column<long>(type: "bigint", nullable: false),
                    fond_initial_devise = table.Column<string>(type: "nchar(3)", nullable: false),
                    montant_compte = table.Column<long>(type: "bigint", nullable: true),
                    montant_compte_devise = table.Column<string>(type: "nchar(3)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sessions_caisse", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "echeances",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    numero = table.Column<int>(type: "int", nullable: false),
                    type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    libelle = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    date_limite = table.Column<DateOnly>(type: "date", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    echeancier_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    montant = table.Column<long>(type: "bigint", nullable: false),
                    montant_devise = table.Column<string>(type: "nchar(3)", nullable: false),
                    montant_paye = table.Column<long>(type: "bigint", nullable: false),
                    montant_paye_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_echeances", x => x.id);
                    table.ForeignKey(
                        name: "fk_echeances_echeanciers_echeancier_id",
                        column: x => x.echeancier_id,
                        principalTable: "echeanciers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "lignes_ecriture",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    compte = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    sens = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    ecriture_comptable_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    montant = table.Column<long>(type: "bigint", nullable: false),
                    montant_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lignes_ecriture", x => x.id);
                    table.ForeignKey(
                        name: "fk_lignes_ecriture_ecritures_ecriture_comptable_id",
                        column: x => x.ecriture_comptable_id,
                        principalTable: "ecritures",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "lignes_frais",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    libelle = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    nombre_echeances = table.Column<int>(type: "int", nullable: false),
                    obligatoire = table.Column<bool>(type: "bit", nullable: false),
                    grille_tarifaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    montant = table.Column<long>(type: "bigint", nullable: false),
                    montant_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lignes_frais", x => x.id);
                    table.ForeignKey(
                        name: "fk_lignes_frais_grilles_tarifaires_grille_tarifaire_id",
                        column: x => x.grille_tarifaire_id,
                        principalTable: "grilles_tarifaires",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "regles_reduction",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    taux = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    rang_minimal = table.Column<int>(type: "int", nullable: false),
                    grille_tarifaire_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    frais_concernes = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_regles_reduction", x => x.id);
                    table.ForeignKey(
                        name: "fk_regles_reduction_grilles_tarifaires_grille_tarifaire_id",
                        column: x => x.grille_tarifaire_id,
                        principalTable: "grilles_tarifaires",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "imputations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    echeance_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    paiement_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    montant = table.Column<long>(type: "bigint", nullable: false),
                    montant_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_imputations", x => x.id);
                    table.ForeignKey(
                        name: "fk_imputations_paiements_paiement_id",
                        column: x => x.paiement_id,
                        principalTable: "paiements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "recus",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    numero = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    jeton_verification = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    emis_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    annule_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    motif_annulation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    paiement_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_recus", x => x.id);
                    table.ForeignKey(
                        name: "fk_recus_paiements_paiement_id",
                        column: x => x.paiement_id,
                        principalTable: "paiements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "encaissements_especes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    paiement_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    numero_recu = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    est_annule = table.Column<bool>(type: "bit", nullable: false),
                    session_de_caisse_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    montant = table.Column<long>(type: "bigint", nullable: false),
                    montant_devise = table.Column<string>(type: "nchar(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_encaissements_especes", x => x.id);
                    table.ForeignKey(
                        name: "fk_encaissements_especes_sessions_caisse_session_de_caisse_id",
                        column: x => x.session_de_caisse_id,
                        principalTable: "sessions_caisse",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_annees_connues_tenant_id",
                table: "annees_connues",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_budgets_tenant_id",
                table: "budgets",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_budgets_tenant_id_annee_scolaire_id",
                table: "budgets",
                columns: new[] { "tenant_id", "annee_scolaire_id" },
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
                name: "ix_comptes_eleves_tenant_id",
                table: "comptes_eleves",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_comptes_eleves_tenant_id_eleve_id",
                table: "comptes_eleves",
                columns: new[] { "tenant_id", "eleve_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_depenses_tenant_id",
                table: "depenses",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_depenses_tenant_id_date",
                table: "depenses",
                columns: new[] { "tenant_id", "date" });

            migrationBuilder.CreateIndex(
                name: "ix_echeances_echeancier_id",
                table: "echeances",
                column: "echeancier_id");

            migrationBuilder.CreateIndex(
                name: "ix_echeances_statut_date_limite",
                table: "echeances",
                columns: new[] { "statut", "date_limite" });

            migrationBuilder.CreateIndex(
                name: "ix_echeances_tenant_id",
                table: "echeances",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_echeanciers_tenant_id",
                table: "echeanciers",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_echeanciers_tenant_id_eleve_id",
                table: "echeanciers",
                columns: new[] { "tenant_id", "eleve_id" });

            migrationBuilder.CreateIndex(
                name: "ix_echeanciers_tenant_id_inscription_id",
                table: "echeanciers",
                columns: new[] { "tenant_id", "inscription_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ecritures_tenant_id",
                table: "ecritures",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_ecritures_tenant_id_date",
                table: "ecritures",
                columns: new[] { "tenant_id", "date" });

            migrationBuilder.CreateIndex(
                name: "ix_encaissements_especes_session_de_caisse_id",
                table: "encaissements_especes",
                column: "session_de_caisse_id");

            migrationBuilder.CreateIndex(
                name: "ix_encaissements_especes_tenant_id",
                table: "encaissements_especes",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_fournisseurs_tenant_id",
                table: "fournisseurs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_grilles_tarifaires_tenant_id",
                table: "grilles_tarifaires",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ux_grilles_brouillons",
                table: "grilles_tarifaires",
                columns: new[] { "tenant_id", "annee_scolaire_id", "niveau" },
                unique: true,
                filter: "publiee_le IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_imputations_echeance",
                table: "imputations",
                column: "echeance_id");

            migrationBuilder.CreateIndex(
                name: "ix_imputations_paiement_id",
                table: "imputations",
                column: "paiement_id");

            migrationBuilder.CreateIndex(
                name: "ix_imputations_tenant_id",
                table: "imputations",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_inscriptions_connues_eleve_id",
                table: "inscriptions_connues",
                column: "eleve_id");

            migrationBuilder.CreateIndex(
                name: "ix_inscriptions_connues_tenant_id",
                table: "inscriptions_connues",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_liens_tuteurs_tenant_id",
                table: "liens_tuteurs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_liens_tuteurs_tuteur_id",
                table: "liens_tuteurs",
                column: "tuteur_id");

            migrationBuilder.CreateIndex(
                name: "ix_lignes_ecriture_ecriture_comptable_id",
                table: "lignes_ecriture",
                column: "ecriture_comptable_id");

            migrationBuilder.CreateIndex(
                name: "ix_lignes_ecriture_tenant_id",
                table: "lignes_ecriture",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_lignes_frais_grille_tarifaire_id",
                table: "lignes_frais",
                column: "grille_tarifaire_id");

            migrationBuilder.CreateIndex(
                name: "ix_lignes_frais_tenant_id",
                table: "lignes_frais",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_outbox_a_publier",
                table: "outbox",
                column: "occurred_at",
                filter: "processed_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_paiements_operateur_reference_operateur",
                table: "paiements",
                columns: new[] { "operateur", "reference_operateur" },
                unique: true,
                filter: "reference_operateur IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_paiements_statut_initie_le",
                table: "paiements",
                columns: new[] { "statut", "initie_le" });

            migrationBuilder.CreateIndex(
                name: "ix_paiements_tenant_id",
                table: "paiements",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_paiements_tenant_id_eleve_id",
                table: "paiements",
                columns: new[] { "tenant_id", "eleve_id" });

            migrationBuilder.CreateIndex(
                name: "ix_recus_jeton_verification",
                table: "recus",
                column: "jeton_verification",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_recus_numero",
                table: "recus",
                column: "numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_recus_paiement_id",
                table: "recus",
                column: "paiement_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_recus_tenant_id",
                table: "recus",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_regles_reduction_grille_tarifaire_id",
                table: "regles_reduction",
                column: "grille_tarifaire_id");

            migrationBuilder.CreateIndex(
                name: "ix_regles_reduction_tenant_id",
                table: "regles_reduction",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_sessions_caisse_tenant_id",
                table: "sessions_caisse",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_sessions_caisse_tenant_id_caissier_id",
                table: "sessions_caisse",
                columns: new[] { "tenant_id", "caissier_id" },
                unique: true,
                filter: "statut = 'Ouverte'");

            migrationBuilder.CreateIndex(
                name: "ix_sessions_caisse_tenant_id_poste",
                table: "sessions_caisse",
                columns: new[] { "tenant_id", "poste" },
                unique: true,
                filter: "statut = 'Ouverte'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "annees_connues");

            migrationBuilder.DropTable(
                name: "budgets");

            migrationBuilder.DropTable(
                name: "classes_connues");

            migrationBuilder.DropTable(
                name: "commandes_hors_ligne");

            migrationBuilder.DropTable(
                name: "comptes_eleves");

            migrationBuilder.DropTable(
                name: "depenses");

            migrationBuilder.DropTable(
                name: "echeances");

            migrationBuilder.DropTable(
                name: "ecoles_actives");

            migrationBuilder.DropTable(
                name: "ecoles_connues");

            migrationBuilder.DropTable(
                name: "encaissements_especes");

            migrationBuilder.DropTable(
                name: "fournisseurs");

            migrationBuilder.DropTable(
                name: "imputations");

            migrationBuilder.DropTable(
                name: "inbox");

            migrationBuilder.DropTable(
                name: "inscriptions_connues");

            migrationBuilder.DropTable(
                name: "liens_tuteurs");

            migrationBuilder.DropTable(
                name: "lignes_ecriture");

            migrationBuilder.DropTable(
                name: "lignes_frais");

            migrationBuilder.DropTable(
                name: "outbox");

            migrationBuilder.DropTable(
                name: "recus");

            migrationBuilder.DropTable(
                name: "regles_reduction");

            migrationBuilder.DropTable(
                name: "echeanciers");

            migrationBuilder.DropTable(
                name: "sessions_caisse");

            migrationBuilder.DropTable(
                name: "ecritures");

            migrationBuilder.DropTable(
                name: "paiements");

            migrationBuilder.DropTable(
                name: "grilles_tarifaires");
        }
    }
}
