using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace LoaderHandbookProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Loaders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Brand = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LoadCapacity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    UpdatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdateBy = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loaders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoaderMalfunctionReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LoaderId = table.Column<int>(type: "integer", nullable: false),
                    MalfunctionDescription = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ProblemStartTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ProblemEndTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaderMalfunctionReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoaderMalfunctionReports_Loaders_LoaderId",
                        column: x => x.LoaderId,
                        principalTable: "Loaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LoaderMalfunctionReports_LoaderId",
                table: "LoaderMalfunctionReports",
                column: "LoaderId");

            migrationBuilder.CreateIndex(
                name: "IX_Loaders_Number",
                table: "Loaders",
                column: "Number",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LoaderMalfunctionReports");

            migrationBuilder.DropTable(
                name: "Loaders");
        }
    }
}
