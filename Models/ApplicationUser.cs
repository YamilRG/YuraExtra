using Microsoft.AspNetCore.Identity;

namespace YuraExtra.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public string NumeroEmpleado { get; set; } = string.Empty;
        public int? DepartamentoId { get; set; }
        public Departamento? Departamento { get; set; }
    }
}
