using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identite.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DemandesReinitialisation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "demandes_reinitialisation",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    utilisateur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    code = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    demandee_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    expire_le = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    essais = table.Column<int>(type: "int", nullable: false),
                    statut = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    version_ligne = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_demandes_reinitialisation", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_demandes_reinitialisation_expire_le",
                table: "demandes_reinitialisation",
                column: "expire_le");

            migrationBuilder.CreateIndex(
                name: "ix_demandes_reinitialisation_utilisateur_demandee_le",
                table: "demandes_reinitialisation",
                columns: new[] { "utilisateur_id", "demandee_le" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "demandes_reinitialisation");
        }
    }
}
