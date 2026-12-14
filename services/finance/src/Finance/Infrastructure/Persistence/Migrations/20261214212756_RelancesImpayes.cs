using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RelancesImpayes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "dossiers_relance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    echeancier_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    en_retard_depuis = table.Column<DateOnly>(type: "date", nullable: false),
                    ouvert_le = table.Column<DateOnly>(type: "date", nullable: false),
                    palier = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    palier_le = table.Column<DateOnly>(type: "date", nullable: false),
                    promesse_jusquau = table.Column<DateOnly>(type: "date", nullable: true),
                    clos_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dossiers_relance", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "actions_relance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    palier = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    auteur = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    resultat = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    promesse = table.Column<DateOnly>(type: "date", nullable: true),
                    dossier_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_actions_relance", x => x.id);
                    table.ForeignKey(
                        name: "fk_actions_relance_dossiers_relance_dossier_id",
                        column: x => x.dossier_id,
                        principalTable: "dossiers_relance",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_actions_relance_dossier_id",
                table: "actions_relance",
                column: "dossier_id");

            migrationBuilder.CreateIndex(
                name: "ix_actions_relance_tenant_id",
                table: "actions_relance",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_dossiers_relance_tenant_id",
                table: "dossiers_relance",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_dossiers_relance_tenant_id_echeancier_id",
                table: "dossiers_relance",
                columns: new[] { "tenant_id", "echeancier_id" },
                unique: true,
                filter: "[clos_le] IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_dossiers_relance_tenant_id_eleve_id",
                table: "dossiers_relance",
                columns: new[] { "tenant_id", "eleve_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "actions_relance");

            migrationBuilder.DropTable(
                name: "dossiers_relance");
        }
    }
}
