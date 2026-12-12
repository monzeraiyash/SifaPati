using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SifaPati.Data.Migrations
{
    /// <inheritdoc />
    public partial class KlinikCalismaSaatleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KlinikCalismaGunleri",
                columns: table => new
                {
                    Gun = table.Column<int>(type: "int", nullable: false),
                    Acilis = table.Column<TimeOnly>(type: "time(0)", precision: 0, nullable: true),
                    Kapanis = table.Column<TimeOnly>(type: "time(0)", precision: 0, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KlinikCalismaGunleri", x => x.Gun);
                    table.CheckConstraint("CK_KlinikCalismaGunleri_Saat", "[Gun] BETWEEN 0 AND 6 AND (([Acilis] IS NULL AND [Kapanis] IS NULL) OR ([Acilis] IS NOT NULL AND [Kapanis] IS NOT NULL AND [Acilis] < [Kapanis]))");
                });

            // İlk haftalık planı mevcut hekim vardiyalarından oluştur.
            migrationBuilder.Sql("""
                INSERT INTO KlinikCalismaGunleri (Gun, Acilis, Kapanis)
                SELECT g.Gun, MIN(m.Baslangic), MAX(m.Bitis)
                FROM (VALUES (0),(1),(2),(3),(4),(5),(6)) g(Gun)
                LEFT JOIN VeterinerMusaitlikleri m ON m.Gun = g.Gun
                GROUP BY g.Gun
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KlinikCalismaGunleri");
        }
    }
}
