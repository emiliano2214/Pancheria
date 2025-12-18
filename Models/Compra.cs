using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Pancheria.Models
{
    public class Compra
    {
        [Key] public int IdCompra { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        // FK a AspNetUsers
        public string UsuarioId { get; set; } = default!;

        [ValidateNever]
        public Usuario? Usuario { get; set; }

        public ICollection<CompraIngrediente> CompraIngredientes { get; set; } = new List<CompraIngrediente>();

        // Total = suma de líneas (Cantidad * PrecioUnitarioDeCadaItem)
        // Si el precio está en Ingrediente.PrecioCompra:
        public decimal Total =>
            CompraIngredientes?.Sum(ci => (ci?.Cantidad ?? 0m) * (ci?.Ingrediente?.PrecioCompra ?? 0m)) ?? 0m;

        
    }
}
