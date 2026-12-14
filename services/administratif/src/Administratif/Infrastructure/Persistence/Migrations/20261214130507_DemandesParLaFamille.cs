using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Administratif.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DemandesParLaFamille : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "par_la_famille",
                table: "demandes_documents",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "par_la_famille",
                table: "demandes_documents");
        }
    }
}
