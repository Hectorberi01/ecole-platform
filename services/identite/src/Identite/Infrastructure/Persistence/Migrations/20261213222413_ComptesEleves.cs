using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identite.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ComptesEleves : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "eleves_lies",
                columns: table => new
                {
                    ecole_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    utilisateur_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    eleve_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_eleves_lies", x => new { x.utilisateur_id, x.ecole_id });
                    table.ForeignKey(
                        name: "fk_eleves_lies_utilisateurs_utilisateur_id",
                        column: x => x.utilisateur_id,
                        principalTable: "utilisateurs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "eleves_lies");
        }
    }
}
