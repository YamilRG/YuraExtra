namespace YuraExtra.Models
{
    public class ResumenLoteKRViewModel
    {
        public int LoteId { get; set; } 
        public DateTime FechaCarga { get; set; }
        public string UsuarioCarga { get; set; } = string.Empty;
        public string GerenteMX { get; set; } = string.Empty;
        public string Departamento { get; set; } = string.Empty;
        public int TotalEmpleados { get; set; }
        public decimal TotalHoras { get; set; }
    }
}
