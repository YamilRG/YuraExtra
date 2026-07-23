using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using YuraExtra.Models;

namespace YuraExtra.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<YuraExtra.Models.Departamento> Departamentos { get; set; } = default!;
        public DbSet<YuraExtra.Models.DepartamentoResponsable> DepartamentoResponsables { get; set; } = default!;
        
        public DbSet<YuraExtra.Models.TiempoExtra> TiempoExtras { get; set; } = default!;

        public DbSet<LoteTiempoExtra> LotesTiempoExtra { get; set; } = default!;
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
             builder.Entity<TiempoExtra>()
                .HasOne(t => t.Departamento)
                .WithMany()
                .HasForeignKey(t => t.DepartamentoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TiempoExtra>()
                .HasOne(t => t.DepartamentoEmpleado)
                .WithMany()
                .HasForeignKey(t => t.DepartamentoEmpleadoId)
                .OnDelete(DeleteBehavior.Restrict);



        }
    }
}
