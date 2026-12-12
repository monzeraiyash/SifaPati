using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SifaPati.Data.Migrations
{
    /// <inheritdoc />
    public partial class VeterinerRoluEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "rol-veteriner", "23a5e78c-abad-48ac-8795-95c04a301b63", "Veteriner", "VETERINER" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "rol-veteriner");
        }
    }
}
