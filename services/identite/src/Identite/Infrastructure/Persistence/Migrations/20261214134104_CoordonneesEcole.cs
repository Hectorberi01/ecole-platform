using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identite.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CoordonneesEcole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "adresse",
                table: "ecoles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "email",
                table: "ecoles",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "telephone",
                table: "ecoles",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "adresse",
                table: "ecoles");

            migrationBuilder.DropColumn(
                name: "email",
                table: "ecoles");

            migrationBuilder.DropColumn(
                name: "telephone",
                table: "ecoles");
        }
    }
}
