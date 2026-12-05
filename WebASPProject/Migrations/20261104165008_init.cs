using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebASPProject.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VacationTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VacationTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vacations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Price = table.Column<int>(type: "int", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    PublishDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vacations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vacations_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vacations_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vacations_VacationTypes_TypeId",
                        column: x => x.TypeId,
                        principalTable: "VacationTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Spain" },
                    { 2, "Norway" },
                    { 3, "France" },
                    { 4, "Thailand" },
                    { 5, "Argentina" }
                });

            migrationBuilder.InsertData(
                table: "Locations",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Barcelona" },
                    { 2, "Oslo" },
                    { 3, "Paris" },
                    { 4, "Phuket" },
                    { 5, "Buenos Aires" },
                    { 6, "Vestland" }
                });

            migrationBuilder.InsertData(
                table: "VacationTypes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Outdor" },
                    { 2, "Historical" },
                    { 3, "Resting" },
                    { 4, "Mixed" }
                });

            migrationBuilder.InsertData(
                table: "Vacations",
                columns: new[] { "Id", "CountryId", "Duration", "LocationId", "Price", "PublishDate", "TypeId" },
                values: new object[,]
                {
                    { 1, 1, 7, 1, 2000, new DateOnly(2026, 1, 1), 4 },
                    { 2, 2, 7, 2, 2000, new DateOnly(2026, 1, 1), 2 },
                    { 3, 3, 7, 3, 2000, new DateOnly(2026, 1, 1), 4 },
                    { 4, 4, 7, 4, 2000, new DateOnly(2026, 1, 1), 3 },
                    { 5, 5, 7, 5, 2000, new DateOnly(2026, 1, 1), 2 },
                    { 6, 5, 3, 5, 2000, new DateOnly(2026, 1, 1), 1 },
                    { 7, 2, 3, 6, 2000, new DateOnly(2026, 1, 1), 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vacations_CountryId",
                table: "Vacations",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Vacations_LocationId",
                table: "Vacations",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Vacations_TypeId",
                table: "Vacations",
                column: "TypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Vacations");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropTable(
                name: "VacationTypes");
        }
    }
}
