using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebComplejoDeportivo_MCV.Migrations
{
    /// <inheritdoc />
    public partial class AgregarNombreComercial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NombreComercial",
                table: "Complejos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NombreComercial",
                table: "Complejos");
        }
    }
}
