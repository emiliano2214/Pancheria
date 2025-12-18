using Microsoft.AspNetCore.Identity;

namespace Pancheria.Models
{
    public class Rol:IdentityRole
    {
        public string descripcion {  get; set; }
    }
}
