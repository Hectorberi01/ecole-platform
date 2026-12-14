using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evaluation.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class BulletinsExternesSaisis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "annee",
                table: "bulletins_recus",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "appreciation",
                table: "bulletins_recus",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "classe",
                table: "bulletins_recus",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "effectif",
                table: "bulletins_recus",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "enregistre_le",
                table: "bulletins_recus",
                type: "datetimeoffset",
                nullable: false,
                defaultValueSql: "SYSDATETIMEOFFSET()");

            migrationBuilder.AddColumn<int>(
                name: "rang",
                table: "bulletins_recus",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "saisi_par",
                table: "bulletins_recus",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "annee",
                table: "bulletins_recus");

            migrationBuilder.DropColumn(
                name: "appreciation",
                table: "bulletins_recus");

            migrationBuilder.DropColumn(
                name: "classe",
                table: "bulletins_recus");

            migrationBuilder.DropColumn(
                name: "effectif",
                table: "bulletins_recus");

            migrationBuilder.DropColumn(
                name: "enregistre_le",
                table: "bulletins_recus");

            migrationBuilder.DropColumn(
                name: "rang",
                table: "bulletins_recus");

            migrationBuilder.DropColumn(
                name: "saisi_par",
                table: "bulletins_recus");
        }
    }
}
