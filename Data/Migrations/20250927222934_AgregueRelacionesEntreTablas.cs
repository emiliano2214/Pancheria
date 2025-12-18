using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pancheria.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregueRelacionesEntreTablas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_compra_ingrediente_IngredienteIdIngrediente",
                table: "compra");

            migrationBuilder.AlterColumn<int>(
                name: "IngredienteIdIngrediente",
                table: "compra",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_compra_ingrediente_IngredienteIdIngrediente",
                table: "compra",
                column: "IngredienteIdIngrediente",
                principalTable: "ingrediente",
                principalColumn: "IdIngrediente",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_compra_ingrediente_IngredienteIdIngrediente",
                table: "compra");

            migrationBuilder.AlterColumn<int>(
                name: "IngredienteIdIngrediente",
                table: "compra",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_compra_ingrediente_IngredienteIdIngrediente",
                table: "compra",
                column: "IngredienteIdIngrediente",
                principalTable: "ingrediente",
                principalColumn: "IdIngrediente");
        }
    }
}
