using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pancheria.Models
{
    public class Venta
    {
        [Key]
        public int IdVenta { get; set; }
        public DateTime Fecha { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        // FK a Producto
        public int IdProducto { get; set; }
        [ValidateNever]
        public Producto Producto { get; set; }

        // Usuario que realiza la venta (empleado)
        public string UsuarioId { get; set; }
        [ValidateNever]
        public Usuario Usuario { get; set; }
        [NotMapped]
        public decimal Total => Cantidad * PrecioUnitario;
    }
}