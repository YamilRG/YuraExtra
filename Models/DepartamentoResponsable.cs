using Microsoft.AspNetCore.Identity;

namespace YuraExtra.Models
{
    public class DepartamentoResponsable
    {
        public int Id { get; set; }

        public int DepartamentoId { get; set; }

        public Departamento? Departamento { get; set; }

        public string UsuarioId { get; set; } = string.Empty;

        public ApplicationUser? Usuario { get; set; }

        // GerenteMX o GerenteKR
        public string TipoResponsable { get; set; } = string.Empty;
    }
}
