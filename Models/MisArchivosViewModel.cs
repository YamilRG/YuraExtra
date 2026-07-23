namespace YuraExtra.Models
{
    public class MisArchivosViewModel
    {
        public int Id { get; set; }

        public DateTime FechaCarga { get; set; }

        public EstadoTiempoExtra Estado { get; set; }

        public decimal TotalHoras { get; set; }
        public int TotalEmpleados { get; set; }
        public string Departamento { get; set; } = string.Empty;
        public int TotalRegistros { get; set; }
        
    }
}
