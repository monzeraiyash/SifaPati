using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SifaPati.Data.Migrations
{
    /// <inheritdoc />
    public partial class EvcilHayvanlarVeUyeRoluEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EvcilHayvanlar",
                columns: table => new
                {
                    EvcilHayvanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SahipId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tur = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Irk = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DogumTarihi = table.Column<DateOnly>(type: "date", nullable: false),
                    Kilo = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvcilHayvanlar", x => x.EvcilHayvanId);
                    table.CheckConstraint("CK_EvcilHayvanlar_Kilo", "[Kilo] > 0");
                    table.ForeignKey(
                        name: "FK_EvcilHayvanlar_AspNetUsers_SahipId",
                        column: x => x.SahipId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "rol-uye", "e3139c99-e2ed-415e-abee-d4b66fae1bfe", "Üye", "ÜYE" });

            // Önceden kayıt olmuş üyeler de aynı hesapla hayvanlarını yönetebilir.
            migrationBuilder.Sql("""
                INSERT INTO AspNetUserRoles (UserId, RoleId)
                SELECT u.Id, 'rol-uye'
                FROM AspNetUsers AS u
                WHERE NOT EXISTS (
                    SELECT 1 FROM AspNetUserRoles AS ur
                    INNER JOIN AspNetRoles AS r ON r.Id = ur.RoleId
                    WHERE ur.UserId = u.Id AND r.NormalizedName = 'ADMIN'
                );
                """);

            migrationBuilder.CreateIndex(
                name: "IX_EvcilHayvanlar_SahipId",
                table: "EvcilHayvanlar",
                column: "SahipId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EvcilHayvanlar");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "rol-uye");
        }
    }
}
