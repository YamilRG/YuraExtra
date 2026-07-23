namespace YuraExtra.Models
{
    public class Departamento
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public ICollection<DepartamentoResponsable>? Responsables { get; set; }
    }
}
