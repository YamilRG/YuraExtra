using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YuraExtra.Migrations
{
    /// <inheritdoc />
    public partial class TiempoExtra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TiempoExtras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroEmpleado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NombreEmpleado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Horas = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Departamento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UsuarioCargaId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GerenteMXId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FechaAprobacionMX = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GerenteKRId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FechaAprobacionKR = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ComentarioRechazo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiempoExtras", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TiempoExtras_AspNetUsers_GerenteKRId",
                        column: x => x.GerenteKRId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TiempoExtras_AspNetUsers_GerenteMXId",
                        column: x => x.GerenteMXId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TiempoExtras_AspNetUsers_UsuarioCargaId",
                        column: x => x.UsuarioCargaId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TiempoExtras_GerenteKRId",
                table: "TiempoExtras",
                column: "GerenteKRId");

            migrationBuilder.CreateIndex(
                name: "IX_TiempoExtras_GerenteMXId",
                table: "TiempoExtras",
                column: "GerenteMXId");

            migrationBuilder.CreateIndex(
                name: "IX_TiempoExtras_UsuarioCargaId",
                table: "TiempoExtras",
                column: "UsuarioCargaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TiempoExtras");
        }
    }
}
