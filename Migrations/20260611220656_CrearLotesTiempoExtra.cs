using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YuraExtra.Migrations
{
    /// <inheritdoc />
    public partial class CrearLotesTiempoExtra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LoteTiempoExtraId",
                table: "TiempoExtras",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LotesTiempoExtra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaCarga = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioCargaId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DepartamentoId = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LotesTiempoExtra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LotesTiempoExtra_AspNetUsers_UsuarioCargaId",
                        column: x => x.UsuarioCargaId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LotesTiempoExtra_Departamentos_DepartamentoId",
                        column: x => x.DepartamentoId,
                        principalTable: "Departamentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TiempoExtras_LoteTiempoExtraId",
                table: "TiempoExtras",
                column: "LoteTiempoExtraId");

            migrationBuilder.CreateIndex(
                name: "IX_LotesTiempoExtra_DepartamentoId",
                table: "LotesTiempoExtra",
                column: "DepartamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_LotesTiempoExtra_UsuarioCargaId",
                table: "LotesTiempoExtra",
                column: "UsuarioCargaId");

            migrationBuilder.AddForeignKey(
                name: "FK_TiempoExtras_LotesTiempoExtra_LoteTiempoExtraId",
                table: "TiempoExtras",
                column: "LoteTiempoExtraId",
                principalTable: "LotesTiempoExtra",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TiempoExtras_LotesTiempoExtra_LoteTiempoExtraId",
                table: "TiempoExtras");

            migrationBuilder.DropTable(
                name: "LotesTiempoExtra");

            migrationBuilder.DropIndex(
                name: "IX_TiempoExtras_LoteTiempoExtraId",
                table: "TiempoExtras");

            migrationBuilder.DropColumn(
                name: "LoteTiempoExtraId",
                table: "TiempoExtras");
        }
    }
}
