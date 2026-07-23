using YuraExtra.Models;

namespace YuraExtra.ViewModels
{
    public class AprobadosRHViewModel
    {
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public int? DepartamentoId { get; set; }
        public List<Departamento> Departamentos { get; set; } = new();
        public List<TiempoExtra> Registros { get; set; } = new();
        public decimal TotalHoras { get; set; }
        public int TotalRegistros { get; set; }
        
    }
}
