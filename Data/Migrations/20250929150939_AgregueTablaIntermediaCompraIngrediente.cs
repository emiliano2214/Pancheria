using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pancheria.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregueTablaIntermediaCompraIngrediente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Quitar FKs que referencian esquemas viejos/sombras
            migrationBuilder.DropForeignKey(
                name: "FK_compra_AspNetUsers_UsuarioId",
                table: "compra");

            migrationBuilder.DropForeignKey(
                name: "FK_compra_ingrediente_IngredienteIdIngrediente",
                table: "compra");

            migrationBuilder.DropForeignKey(
                name: "FK_productoIngredientes_ingrediente_IngredienteIdIngrediente",
                table: "productoIngredientes");

            migrationBuilder.DropForeignKey(
                name: "FK_productoIngredientes_producto_ProductoIdProducto",
                table: "productoIngredientes");

            migrationBuilder.DropForeignKey(
                name: "FK_venta_AspNetUsers_UsuarioId",
                table: "venta");

            migrationBuilder.DropForeignKey(
                name: "FK_venta_producto_ProductoIdProducto",
                table: "venta");

            // Índices y columnas antiguas
            migrationBuilder.DropIndex(
                name: "IX_venta_ProductoIdProducto",
                table: "venta");

            migrationBuilder.DropIndex(
                name: "IX_productoIngredientes_IngredienteIdIngrediente",
                table: "productoIngredientes");

            migrationBuilder.DropIndex(
                name: "IX_productoIngredientes_ProductoIdProducto",
                table: "productoIngredientes");

            migrationBuilder.DropIndex(
                name: "IX_compra_IngredienteIdIngrediente",
                table: "compra");

            // Columnas sombra / obsoletas
            migrationBuilder.DropColumn(
                name: "ProductoIdProducto",
                table: "venta");

            migrationBuilder.DropColumn(
                name: "IngredienteIdIngrediente",
                table: "productoIngredientes");

            migrationBuilder.DropColumn(
                name: "ProductoIdProducto",
                table: "productoIngredientes");

            migrationBuilder.DropColumn(
                name: "IdIngrediente",
                table: "compra");

            migrationBuilder.DropColumn(
                name: "IngredienteIdIngrediente",
                table: "compra");

            // --- ¡Clave! En vez de AlterColumn (que rompe por IDENTITY), DROPEAMOS y RECREAMOS la tabla ---
            migrationBuilder.DropTable(
                name: "productoIngredientes");

            migrationBuilder.CreateTable(
                name: "productoIngredientes",
                columns: table => new
                {
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    IdIngrediente = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_productoIngredientes", x => new { x.IdProducto, x.IdIngrediente });
                    table.ForeignKey(
                        name: "FK_productoIngredientes_ingrediente_IdIngrediente",
                        column: x => x.IdIngrediente,
                        principalTable: "ingrediente",
                        principalColumn: "IdIngrediente",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_productoIngredientes_producto_IdProducto",
                        column: x => x.IdProducto,
                        principalTable: "producto",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Cascade);
                });

            // Nueva tabla compraIngredientes (Id identity + índice único)
            migrationBuilder.CreateTable(
                name: "compraIngredientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCompra = table.Column<int>(type: "int", nullable: false),
                    IdIngrediente = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compraIngredientes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_compraIngredientes_compra_IdCompra",
                        column: x => x.IdCompra,
                        principalTable: "compra",
                        principalColumn: "IdCompra",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_compraIngredientes_ingrediente_IdIngrediente",
                        column: x => x.IdIngrediente,
                        principalTable: "ingrediente",
                        principalColumn: "IdIngrediente",
                        onDelete: ReferentialAction.Restrict); // evita multiple cascade paths
                });

            // Índices
            migrationBuilder.CreateIndex(
                name: "IX_venta_IdProducto",
                table: "venta",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_productoIngredientes_IdIngrediente",
                table: "productoIngredientes",
                column: "IdIngrediente");

            migrationBuilder.CreateIndex(
                name: "IX_compraIngredientes_IdCompra_IdIngrediente",
                table: "compraIngredientes",
                columns: new[] { "IdCompra", "IdIngrediente" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_compraIngredientes_IdIngrediente",
                table: "compraIngredientes",
                column: "IdIngrediente");

            // FKs reestablecidas con las reglas correctas
            migrationBuilder.AddForeignKey(
                name: "FK_compra_AspNetUsers_UsuarioId",
                table: "compra",
                column: "UsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_venta_AspNetUsers_UsuarioId",
                table: "venta",
                column: "UsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_venta_producto_IdProducto",
                table: "venta",
                column: "IdProducto",
                principalTable: "producto",
                principalColumn: "IdProducto",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revertir FKs nuevas
            migrationBuilder.DropForeignKey(
                name: "FK_compra_AspNetUsers_UsuarioId",
                table: "compra");

            migrationBuilder.DropForeignKey(
                name: "FK_venta_AspNetUsers_UsuarioId",
                table: "venta");

            migrationBuilder.DropForeignKey(
                name: "FK_venta_producto_IdProducto",
                table: "venta");

            // Drop tablas nuevas
            migrationBuilder.DropTable(
                name: "compraIngredientes");

            migrationBuilder.DropTable(
                name: "productoIngredientes");

            // Restaurar esquema anterior de productoIngredientes (con IdProducto identity + sombras)
            migrationBuilder.CreateTable(
                name: "productoIngredientes",
                columns: table => new
                {
                    IdProducto = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IngredienteIdIngrediente = table.Column<int>(type: "int", nullable: false),
                    ProductoIdProducto = table.Column<int>(type: "int", nullable: false),
                    IdIngrediente = table.Column<int>(type: "int", nullable: false), // si existía antes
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

            // Reponer columnas previas
            migrationBuilder.AddColumn<int>(
                name: "ProductoIdProducto",
                table: "venta",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdIngrediente",
                table: "compra",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IngredienteIdIngrediente",
                table: "compra",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Índices previos
            migrationBuilder.CreateIndex(
                name: "IX_venta_ProductoIdProducto",
                table: "venta",
                column: "ProductoIdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_productoIngredientes_IngredienteIdIngrediente",
                table: "productoIngredientes",
                column: "IngredienteIdIngrediente");

            migrationBuilder.CreateIndex(
                name: "IX_productoIngredientes_ProductoIdProducto",
                table: "productoIngredientes",
                column: "ProductoIdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_compra_IngredienteIdIngrediente",
                table: "compra",
                column: "IngredienteIdIngrediente");

            // FKs previas
            migrationBuilder.AddForeignKey(
                name: "FK_compra_AspNetUsers_UsuarioId",
                table: "compra",
                column: "UsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_compra_ingrediente_IngredienteIdIngrediente",
                table: "compra",
                column: "IngredienteIdIngrediente",
                principalTable: "ingrediente",
                principalColumn: "IdIngrediente",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_productoIngredientes_ingrediente_IngredienteIdIngrediente",
                table: "productoIngredientes",
                column: "IngredienteIdIngrediente",
                principalTable: "ingrediente",
                principalColumn: "IdIngrediente",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_productoIngredientes_producto_ProductoIdProducto",
                table: "productoIngredientes",
                column: "ProductoIdProducto",
                principalTable: "producto",
                principalColumn: "IdProducto",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_venta_AspNetUsers_UsuarioId",
                table: "venta",
                column: "UsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_venta_producto_ProductoIdProducto",
                table: "venta",
                column: "ProductoIdProducto",
                principalTable: "producto",
                principalColumn: "IdProducto",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
