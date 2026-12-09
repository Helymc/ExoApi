using ExoApi.Domains;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Contexts
{
    /// <summary>
    /// Contexto do Entity Framework que faz a ponte entre a aplicação e o SQL Server.
    /// </summary>
    public class ExoContext : DbContext
    {
        public ExoContext(DbContextOptions<ExoContext> options) : base(options)
        {
        }

        public DbSet<Projeto> Projetos => Set<Projeto>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
