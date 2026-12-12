using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SifaPati.Data.Migrations
{
    /// <inheritdoc />
    public partial class RandevuMuayeneNotuEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MuayeneNotu",
                table: "Randevular",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MuayeneNotuSurumu",
                table: "Randevular",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Randevular_MuayeneNotu",
                table: "Randevular",
                sql: "[MuayeneNotu] IS NULL OR [Durum] = 3");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Randevular_MuayeneNotu",
                table: "Randevular");

            migrationBuilder.DropColumn(
                name: "MuayeneNotu",
                table: "Randevular");

            migrationBuilder.DropColumn(
                name: "MuayeneNotuSurumu",
                table: "Randevular");
        }
    }
}
