using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YuraExtra.Migrations
{
    /// <inheritdoc />
    public partial class CamposExcelUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "Departamento",
                table: "TiempoExtras");

            migrationBuilder.DropColumn(
                name: "GerenteKRId",
                table: "TiempoExtras");

            migrationBuilder.DropColumn(
                name: "GerenteMXId",
                table: "TiempoExtras");

            migrationBuilder.AlterColumn<int>(
                name: "Estado",
                table: "TiempoExtras",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "DepartamentoId",
                table: "TiempoExtras",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TiempoExtras_DepartamentoId",
                table: "TiempoExtras",
                column: "DepartamentoId");

            migrationBuilder.AddForeignKey(
                name: "FK_TiempoExtras_Departamentos_DepartamentoId",
                table: "TiempoExtras",
                column: "DepartamentoId",
                principalTable: "Departamentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TiempoExtras_Departamentos_DepartamentoId",
                table: "TiempoExtras");

            migrationBuilder.DropIndex(
                name: "IX_TiempoExtras_DepartamentoId",
                table: "TiempoExtras");

            migrationBuilder.DropColumn(
                name: "DepartamentoId",
                table: "TiempoExtras");

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "TiempoExtras",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Departamento",
                table: "TiempoExtras",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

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
    }
}
