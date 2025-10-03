using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tallandia.Data.Migrations
{
    /// <inheritdoc />
    public partial class TallandiaSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Autos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kenteken = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    Merk = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Automaat = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Autos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Leerlingen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Adress = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Woonplaats = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leerlingen", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Leraren",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leraren", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Lessen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Datum = table.Column<DateOnly>(type: "date", nullable: false),
                    Tijd = table.Column<TimeOnly>(type: "time", nullable: false),
                    LeerlingId = table.Column<int>(type: "int", nullable: false),
                    LeraarId = table.Column<int>(type: "int", nullable: false),
                    AutoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lessen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lessen_Autos_AutoId",
                        column: x => x.AutoId,
                        principalTable: "Autos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Lessen_Leerlingen_LeerlingId",
                        column: x => x.LeerlingId,
                        principalTable: "Leerlingen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Lessen_Leraren_LeraarId",
                        column: x => x.LeraarId,
                        principalTable: "Leraren",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Lessen_AutoId",
                table: "Lessen",
                column: "AutoId");

            migrationBuilder.CreateIndex(
                name: "IX_Lessen_LeerlingId",
                table: "Lessen",
                column: "LeerlingId");

            migrationBuilder.CreateIndex(
                name: "IX_Lessen_LeraarId",
                table: "Lessen",
                column: "LeraarId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Lessen");

            migrationBuilder.DropTable(
                name: "Autos");

            migrationBuilder.DropTable(
                name: "Leerlingen");

            migrationBuilder.DropTable(
                name: "Leraren");
        }
    }
}
