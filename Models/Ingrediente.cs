// Ingrediente.cs
using System.ComponentModel.DataAnnotations;

namespace Pancheria.Models
{
    public class Ingrediente
    {
        [Key] public int IdIngrediente { get; set; }
        public string Nombre { get; set; }
        public decimal PrecioCompra { get; set; }
        public string UnidadMedida { get; set; }

        // Relación con productos
        public ICollection<ProductoIngrediente> ProductoIngredientes { get; set; } = new List<ProductoIngrediente>();

        // Relación con compras (vía puente)
        public ICollection<CompraIngrediente> CompraIngredientes { get; set; } = new List<CompraIngrediente>();
    }
}
