using AutorizacionSri.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AutorizacionSri.Infrastructure.Data
{
    public class AutSriDbContext : DbContext
    {
        public AutSriDbContext(DbContextOptions<AutSriDbContext> options) : base(options) { }

        // Integraciones
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Credencial> Credenciales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Empresa
            modelBuilder.Entity<Empresa>(entity =>
            {
                entity.ToTable("Empresas");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Ruc).HasMaxLength(13).IsRequired();
                entity.HasIndex(x => x.Ruc).IsUnique();
                entity.Property(x => x.RazonSocial).HasMaxLength(250).IsRequired();
            });
            // Credencial
            modelBuilder.Entity<Credencial>(entity =>
            {
                entity.ToTable("Credenciales");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.NombreSistema).HasMaxLength(100).IsRequired();
                entity.Property(x => x.TokenHash).HasMaxLength(64).IsRequired();
                entity.HasIndex(x => x.TokenHash).IsUnique();
                // Relación Empresa - Credenciales
                entity.HasOne(x => x.Empresa)
                    .WithMany(x => x.Credenciales)
                    .HasForeignKey(x => x.EmpresaId)
                    .OnDelete(DeleteBehavior.Restrict); // Si se quiere eliminar una empresa no permitira eliminarla si tiene credenciales asociadas
            });

        }

    }
}
