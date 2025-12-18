// CompraIngrediente.cs  (PK simple con índice único)
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Pancheria.Models
{
    [Index(nameof(IdCompra), nameof(IdIngrediente), IsUnique = true)]
    public class CompraIngrediente
    {
        [Key] 
        public int Id { get; set; }          // PK surrogate
        public int IdCompra { get; set; }
        public Compra Compra { get; set; } = default!;

        public int IdIngrediente { get; set; }
        public Ingrediente Ingrediente { get; set; } = default!;

        public int Cantidad { get; set; }
    }
}
