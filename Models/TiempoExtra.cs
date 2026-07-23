namespace YuraExtra.Models
{
    public class TiempoExtra
    {
        public int Id { get; set; }

        public string NumeroEmpleado { get; set; } = string.Empty;

        public string NombreEmpleado { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }

        public decimal Horas { get; set; }
        public string Planta { get; set; } = string.Empty;

        // DEPARTAMENTO QUE APRUEBA
        public int DepartamentoId { get; set; }
        public Departamento? Departamento { get; set; }

        // DEPARTAMENTO AL QUE PERTENECE EMPLEADO
        public int? DepartamentoEmpleadoId { get; set; }
        public Departamento? DepartamentoEmpleado { get; set; }
        public string Area { get; set; } = string.Empty;

        public string SubArea { get; set; } = string.Empty;

        public string Clasificacion { get; set; } = string.Empty;

        public string Turno { get; set; } = string.Empty;

        public EstadoTiempoExtra Estado { get; set; } = EstadoTiempoExtra.PendienteMX;

        // EMPLEADO QUE SUBIÓ
        public string UsuarioCargaId { get; set; } = string.Empty;

        public ApplicationUser? UsuarioCarga { get; set; }

        public LoteTiempoExtra? LoteTiempoExtra { get; set; }
        // APROBACIÓN MX
        public string? GerenteMXId { get; set; }
        public ApplicationUser? GerenteMX { get; set; }

        public DateTime? FechaAprobacionMX { get; set; }

        // APROBACIÓN KR
        public string? GerenteKRId { get; set; }
        public ApplicationUser? GerenteKR { get; set; }

        public DateTime? FechaAprobacionKR { get; set; }

        // RECHAZO
        public string? ComentarioRechazo { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public int? LoteTiempoExtraId { get; set; }

        
    }

    public enum EstadoTiempoExtra
    {
        PendienteMX,
        AprobadoMX,
        RechazadoMX,
        PendienteKR,
        AprobadoKR,
        RechazadoKR
    }
}