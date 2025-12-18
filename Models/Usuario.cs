using Microsoft.AspNetCore.Identity;

namespace Pancheria.Models
{
    public class Usuario:IdentityUser
    {
        public DateTime FechadeInscripcion { get; set; }
    }
}
