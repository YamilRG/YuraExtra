using System.ComponentModel.DataAnnotations;

namespace YuraExtra.ViewModels
{
    public class CreateUserViewModel
    {
        [Required]
        public string NombreCompleto { get; set; }
        [Required]
        public string NumeroEmpleado { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string Rol { get; set; }

        public int? DepartamentoId { get; set; }
    }
}
