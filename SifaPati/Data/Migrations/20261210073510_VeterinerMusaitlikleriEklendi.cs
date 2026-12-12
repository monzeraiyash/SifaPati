using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SifaPati.Data.Migrations
{
    /// <inheritdoc />
    public partial class VeterinerMusaitlikleriEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VeterinerMusaitlikleri",
                columns: table => new
                {
                    VeterinerMusaitligiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VeterinerId = table.Column<int>(type: "int", nullable: false),
                    Gun = table.Column<int>(type: "int", nullable: false),
                    Baslangic = table.Column<TimeOnly>(type: "time(0)", precision: 0, nullable: false),
                    Bitis = table.Column<TimeOnly>(type: "time(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VeterinerMusaitlikleri", x => x.VeterinerMusaitligiId);
                    table.CheckConstraint("CK_VeterinerMusaitlikleri_Gun", "[Gun] BETWEEN 0 AND 6");
                    table.CheckConstraint("CK_VeterinerMusaitlikleri_Saat", "[Baslangic] < [Bitis]");
                    table.ForeignKey(
                        name: "FK_VeterinerMusaitlikleri_Veterinerler_VeterinerId",
                        column: x => x.VeterinerId,
                        principalTable: "Veterinerler",
                        principalColumn: "VeterinerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VeterinerMusaitlikleri_VeterinerId_Gun_Baslangic",
                table: "VeterinerMusaitlikleri",
                columns: new[] { "VeterinerId", "Gun", "Baslangic" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VeterinerMusaitlikleri");
        }
    }
}
