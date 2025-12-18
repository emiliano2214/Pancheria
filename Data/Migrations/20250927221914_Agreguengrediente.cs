using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pancheria.Data.Migrations
{
    /// <inheritdoc />
    public partial class Agreguengrediente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IngredienteIdIngrediente",
                table: "compra",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ingrediente",
                columns: table => new
                {
                    IdIngrediente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrecioCompra = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnidadMedida = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ingrediente", x => x.IdIngrediente);
                });

            migrationBuilder.CreateIndex(
                name: "IX_compra_IngredienteIdIngrediente",
                table: "compra",
                column: "IngredienteIdIngrediente");

            migrationBuilder.AddForeignKey(
                name: "FK_compra_ingrediente_IngredienteIdIngrediente",
                table: "compra",
                column: "IngredienteIdIngrediente",
                principalTable: "ingrediente",
                principalColumn: "IdIngrediente");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_compra_ingrediente_IngredienteIdIngrediente",
                table: "compra");

            migrationBuilder.DropTable(
                name: "ingrediente");

            migrationBuilder.DropIndex(
                name: "IX_compra_IngredienteIdIngrediente",
                table: "compra");

            migrationBuilder.DropColumn(
                name: "IngredienteIdIngrediente",
                table: "compra");
        }
    }
}
