using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MemorandumSistema.Migrations
{
    /// <inheritdoc />
    public partial class FixDepartamentoController : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Memorandums_Departamento_DepartamentoId",
                table: "Memorandums");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Departamento",
                table: "Departamento");

            migrationBuilder.RenameTable(
                name: "Departamento",
                newName: "Departamentos");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Departamentos",
                table: "Departamentos",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Departamentos_Activo",
                table: "Departamentos",
                column: "Activo");

            migrationBuilder.CreateIndex(
                name: "IX_Departamentos_Codigo",
                table: "Departamentos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departamentos_Nombre",
                table: "Departamentos",
                column: "Nombre",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Memorandums_Departamentos_DepartamentoId",
                table: "Memorandums",
                column: "DepartamentoId",
                principalTable: "Departamentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Memorandums_Departamentos_DepartamentoId",
                table: "Memorandums");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Departamentos",
                table: "Departamentos");

            migrationBuilder.DropIndex(
                name: "IX_Departamentos_Activo",
                table: "Departamentos");

            migrationBuilder.DropIndex(
                name: "IX_Departamentos_Codigo",
                table: "Departamentos");

            migrationBuilder.DropIndex(
                name: "IX_Departamentos_Nombre",
                table: "Departamentos");

            migrationBuilder.RenameTable(
                name: "Departamentos",
                newName: "Departamento");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Departamento",
                table: "Departamento",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Memorandums_Departamento_DepartamentoId",
                table: "Memorandums",
                column: "DepartamentoId",
                principalTable: "Departamento",
                principalColumn: "Id");
        }
    }
}
