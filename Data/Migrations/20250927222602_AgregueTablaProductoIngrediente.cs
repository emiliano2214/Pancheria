using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pancheria.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregueTablaProductoIngrediente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "productoIngredientes",
                columns: table => new
                {
                    IdProducto = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductoIdProducto = table.Column<int>(type: "int", nullable: false),
                    IdIngrediente = table.Column<int>(type: "int", nullable: false),
                    IngredienteIdIngrediente = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_productoIngredientes", x => x.IdProducto);
                    table.ForeignKey(
                        name: "FK_productoIngredientes_ingrediente_IngredienteIdIngrediente",
                        column: x => x.IngredienteIdIngrediente,
                        principalTable: "ingrediente",
                        principalColumn: "IdIngrediente",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_productoIngredientes_producto_ProductoIdProducto",
                        column: x => x.ProductoIdProducto,
                        principalTable: "producto",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_productoIngredientes_IngredienteIdIngrediente",
                table: "productoIngredientes",
                column: "IngredienteIdIngrediente");

            migrationBuilder.CreateIndex(
                name: "IX_productoIngredientes_ProductoIdProducto",
                table: "productoIngredientes",
                column: "ProductoIdProducto");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "productoIngredientes");
        }
    }
}
