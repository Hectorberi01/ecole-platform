using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MoyensPaiement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "frais_payeur",
                table: "paiements",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "frais_payeur_devise",
                table: "paiements",
                type: "nchar(3)",
                nullable: false,
                defaultValue: "XOF");

            migrationBuilder.CreateTable(
                name: "moyens_paiement",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    operateur = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ouvert_parents = table.Column<bool>(type: "bit", nullable: false),
                    ouvert_caisse = table.Column<bool>(type: "bit", nullable: false),
                    taux_frais = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                    frais_au_parent = table.Column<bool>(type: "bit", nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_moyens_paiement", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_moyens_paiement_tenant_id",
                table: "moyens_paiement",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_moyens_paiement_tenant_id_operateur",
                table: "moyens_paiement",
                columns: new[] { "tenant_id", "operateur" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "moyens_paiement");

            migrationBuilder.DropColumn(
                name: "frais_payeur",
                table: "paiements");

            migrationBuilder.DropColumn(
                name: "frais_payeur_devise",
                table: "paiements");
        }
    }
}
