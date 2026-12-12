using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SifaPati.Data.Migrations
{
    /// <inheritdoc />
    public partial class AsiKayitlariEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AsiKayitlari",
                columns: table => new
                {
                    AsiKaydiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EvcilHayvanId = table.Column<int>(type: "int", nullable: false),
                    AsiAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YapildigiTarih = table.Column<DateOnly>(type: "date", nullable: false),
                    SonrakiDozTarihi = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsiKayitlari", x => x.AsiKaydiId);
                    table.CheckConstraint("CK_AsiKayitlari_SonrakiDoz", "[SonrakiDozTarihi] > [YapildigiTarih]");
                    table.ForeignKey(
                        name: "FK_AsiKayitlari_EvcilHayvanlar_EvcilHayvanId",
                        column: x => x.EvcilHayvanId,
                        principalTable: "EvcilHayvanlar",
                        principalColumn: "EvcilHayvanId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AsiKayitlari_EvcilHayvanId",
                table: "AsiKayitlari",
                column: "EvcilHayvanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsiKayitlari");
        }
    }
}
