using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MemorandumSistema.Models;

namespace MemorandumSistema.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Memorandum> Memorandums { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }  // ¡CORREGIDO! (Plural)

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Memorandum>(entity =>
            {
                // Índice único para folio
                entity.HasIndex(m => m.Folio).IsUnique();

                // Índices para búsquedas
                entity.HasIndex(m => m.Estatus);
                entity.HasIndex(m => m.Fecha);
                entity.HasIndex(m => m.UsuarioId);

                // RELACIÓN con ApplicationUser
                entity.HasOne(m => m.Usuario)
                      .WithMany(u => u.Memorandums)
                      .HasForeignKey(m => m.UsuarioId)
                      .OnDelete(DeleteBehavior.Restrict);

                // RELACIÓN con Departamento (AGREGAR ESTO)
                entity.HasOne(m => m.Departamento)
                      .WithMany(d => d.Memorandums)
                      .HasForeignKey(m => m.DepartamentoId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Configuración para Departamento (AGREGAR ESTO)
            builder.Entity<Departamento>(entity =>
            {
                entity.HasIndex(d => d.Nombre).IsUnique();
                entity.HasIndex(d => d.Codigo).IsUnique();
                entity.HasIndex(d => d.Activo);
            });
        }
    }
}