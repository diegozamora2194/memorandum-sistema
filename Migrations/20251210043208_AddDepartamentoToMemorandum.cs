using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MemorandumSistema.Migrations
{
    /// <inheritdoc />
    public partial class AddDepartamentoToMemorandum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartamentoId",
                table: "Memorandums",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Departamento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Codigo = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    Responsable = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departamento", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Memorandums_DepartamentoId",
                table: "Memorandums",
                column: "DepartamentoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Memorandums_Departamento_DepartamentoId",
                table: "Memorandums",
                column: "DepartamentoId",
                principalTable: "Departamento",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Memorandums_Departamento_DepartamentoId",
                table: "Memorandums");

            migrationBuilder.DropTable(
                name: "Departamento");

            migrationBuilder.DropIndex(
                name: "IX_Memorandums_DepartamentoId",
                table: "Memorandums");

            migrationBuilder.DropColumn(
                name: "DepartamentoId",
                table: "Memorandums");
        }
    }
}
