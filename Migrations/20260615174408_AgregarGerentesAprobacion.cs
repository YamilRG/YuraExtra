using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YuraExtra.Migrations
{
    /// <inheritdoc />
    public partial class AgregarGerentesAprobacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GerenteKRId",
                table: "TiempoExtras",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GerenteMXId",
                table: "TiempoExtras",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TiempoExtras_GerenteKRId",
                table: "TiempoExtras",
                column: "GerenteKRId");

            migrationBuilder.CreateIndex(
                name: "IX_TiempoExtras_GerenteMXId",
                table: "TiempoExtras",
                column: "GerenteMXId");

            migrationBuilder.AddForeignKey(
                name: "FK_TiempoExtras_AspNetUsers_GerenteKRId",
                table: "TiempoExtras",
                column: "GerenteKRId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TiempoExtras_AspNetUsers_GerenteMXId",
                table: "TiempoExtras",
                column: "GerenteMXId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TiempoExtras_AspNetUsers_GerenteKRId",
                table: "TiempoExtras");

            migrationBuilder.DropForeignKey(
                name: "FK_TiempoExtras_AspNetUsers_GerenteMXId",
                table: "TiempoExtras");

            migrationBuilder.DropIndex(
                name: "IX_TiempoExtras_GerenteKRId",
                table: "TiempoExtras");

            migrationBuilder.DropIndex(
                name: "IX_TiempoExtras_GerenteMXId",
                table: "TiempoExtras");

            migrationBuilder.DropColumn(
                name: "GerenteKRId",
                table: "TiempoExtras");

            migrationBuilder.DropColumn(
                name: "GerenteMXId",
                table: "TiempoExtras");
        }
    }
}
