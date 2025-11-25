using LAB14.Models;
using Microsoft.EntityFrameworkCore;

namespace LAB14.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Persona> Personas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar tabla Usuarios
            modelBuilder.Entity<Usuario>()
                .HasKey(u => u.UserId);

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.UserName)
                .IsUnique();

            // Configurar tabla Personas
            modelBuilder.Entity<Persona>()
                .HasKey(p => p.PersonaId);
        }
    }
}
