using System.ComponentModel.DataAnnotations;


namespace YuraExtra.Models
{
    public class LoteTiempoExtra
    {
        public int Id { get; set; }
        public DateTime FechaCarga { get; set; } = DateTime.Now;
        public string UsuarioCargaId { get; set; } = string.Empty;
        public ApplicationUser? UsuarioCarga { get; set; }

        public int DepartamentoId { get; set; }

        public Departamento? Departamento { get; set; }

        public EstadoTiempoExtra Estado { get; set; }
            = EstadoTiempoExtra.PendienteMX;

        // Navegación
        public ICollection<TiempoExtra> TiempoExtras
            = new List<TiempoExtra>();
    }
}
