using System.ComponentModel.DataAnnotations;

namespace Pancheria.Models
{
    public class VentaProducto
    {
        [Key]
        public int IdVentaProducto { get; set; }

        public int IdVenta { get; set; }
        public Venta Venta { get; set; }

        public int IdProducto { get; set; }
        public Producto Producto { get; set; }

        public int Cantidad { get; set; }  
    }

}