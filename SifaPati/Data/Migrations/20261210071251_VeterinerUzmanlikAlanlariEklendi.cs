using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SifaPati.Data.Migrations
{
    /// <inheritdoc />
    public partial class VeterinerUzmanlikAlanlariEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UzmanlikAlanlari",
                columns: table => new
                {
                    UzmanlikAlaniId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UzmanlikAdi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UzmanlikAlanlari", x => x.UzmanlikAlaniId);
                });

            migrationBuilder.CreateTable(
                name: "VeterinerUzmanlikAlanlari",
                columns: table => new
                {
                    VeterinerId = table.Column<int>(type: "int", nullable: false),
                    UzmanlikAlaniId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VeterinerUzmanlikAlanlari", x => new { x.VeterinerId, x.UzmanlikAlaniId });
                    table.ForeignKey(
                        name: "FK_VeterinerUzmanlikAlanlari_UzmanlikAlanlari_UzmanlikAlaniId",
                        column: x => x.UzmanlikAlaniId,
                        principalTable: "UzmanlikAlanlari",
                        principalColumn: "UzmanlikAlaniId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VeterinerUzmanlikAlanlari_Veterinerler_VeterinerId",
                        column: x => x.VeterinerId,
                        principalTable: "Veterinerler",
                        principalColumn: "VeterinerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "UzmanlikAlanlari",
                columns: new[] { "UzmanlikAlaniId", "UzmanlikAdi" },
                values: new object[,]
                {
                    { 1, "Küçük Hayvan" },
                    { 2, "Egzotik Hayvan" },
                    { 3, "Cerrahi" },
                    { 4, "Dermatoloji" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_VeterinerUzmanlikAlanlari_UzmanlikAlaniId",
                table: "VeterinerUzmanlikAlanlari",
                column: "UzmanlikAlaniId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VeterinerUzmanlikAlanlari");

            migrationBuilder.DropTable(
                name: "UzmanlikAlanlari");
        }
    }
}
