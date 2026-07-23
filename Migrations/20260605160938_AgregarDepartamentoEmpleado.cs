using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YuraExtra.Migrations
{
    /// <inheritdoc />
    public partial class AgregarDepartamentoEmpleado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TiempoExtras_Departamentos_DepartamentoId",
                table: "TiempoExtras");

            migrationBuilder.AddColumn<int>(
                name: "DepartamentoEmpleadoId",
                table: "TiempoExtras",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TiempoExtras_DepartamentoEmpleadoId",
                table: "TiempoExtras",
                column: "DepartamentoEmpleadoId");

            migrationBuilder.AddForeignKey(
                name: "FK_TiempoExtras_Departamentos_DepartamentoEmpleadoId",
                table: "TiempoExtras",
                column: "DepartamentoEmpleadoId",
                principalTable: "Departamentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TiempoExtras_Departamentos_DepartamentoId",
                table: "TiempoExtras",
                column: "DepartamentoId",
                principalTable: "Departamentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TiempoExtras_Departamentos_DepartamentoEmpleadoId",
                table: "TiempoExtras");

            migrationBuilder.DropForeignKey(
                name: "FK_TiempoExtras_Departamentos_DepartamentoId",
                table: "TiempoExtras");

            migrationBuilder.DropIndex(
                name: "IX_TiempoExtras_DepartamentoEmpleadoId",
                table: "TiempoExtras");

            migrationBuilder.DropColumn(
                name: "DepartamentoEmpleadoId",
                table: "TiempoExtras");

            migrationBuilder.AddForeignKey(
                name: "FK_TiempoExtras_Departamentos_DepartamentoId",
                table: "TiempoExtras",
                column: "DepartamentoId",
                principalTable: "Departamentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
