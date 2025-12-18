using System.ComponentModel.DataAnnotations;

namespace Pancheria.Models
{
    public class Producto
    {
        [Key]
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public decimal PrecioVenta { get; set; }
        public string Descripcion { get; set; }

        // Relación: un producto puede estar compuesto por varios ingredientes
        public List<ProductoIngrediente> ProductoIngredientes { get; set; } = new();

        // Relación con ventas
        public List<Venta> Ventas { get; set; } = new List<Venta>();
    }
}
