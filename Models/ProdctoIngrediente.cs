using System.ComponentModel.DataAnnotations;

namespace Pancheria.Models
{
    public class ProductoIngrediente
    {
        
        public int IdProducto { get; set; }
        public Producto Producto { get; set; } 

        public int IdIngrediente { get; set; }
        public Ingrediente Ingrediente { get; set; }

        public int Cantidad { get; set; }  
    }
}

