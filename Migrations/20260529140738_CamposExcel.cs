using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YuraExtra.Migrations
{
    /// <inheritdoc />
    public partial class CamposExcel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Area",
                table: "TiempoExtras",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Clasificacion",
                table: "TiempoExtras",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Planta",
                table: "TiempoExtras",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SubArea",
                table: "TiempoExtras",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Turno",
                table: "TiempoExtras",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Area",
                table: "TiempoExtras");

            migrationBuilder.DropColumn(
                name: "Clasificacion",
                table: "TiempoExtras");

            migrationBuilder.DropColumn(
                name: "Planta",
                table: "TiempoExtras");

            migrationBuilder.DropColumn(
                name: "SubArea",
                table: "TiempoExtras");

            migrationBuilder.DropColumn(
                name: "Turno",
                table: "TiempoExtras");
        }
    }
}
