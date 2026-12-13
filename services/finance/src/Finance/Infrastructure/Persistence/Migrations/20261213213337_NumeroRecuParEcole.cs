using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class NumeroRecuParEcole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_recus_numero",
                table: "recus");

            migrationBuilder.DropIndex(
                name: "ix_recus_tenant_id",
                table: "recus");

            migrationBuilder.CreateIndex(
                name: "ix_recus_numero",
                table: "recus",
                columns: new[] { "tenant_id", "numero" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_recus_numero",
                table: "recus");

            migrationBuilder.CreateIndex(
                name: "ix_recus_numero",
                table: "recus",
                column: "numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_recus_tenant_id",
                table: "recus",
                column: "tenant_id");
        }
    }
}
