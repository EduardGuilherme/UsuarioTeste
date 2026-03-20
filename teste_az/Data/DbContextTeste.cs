using Microsoft.EntityFrameworkCore;
using teste_az.Data.Map;
using teste_az.Model;

namespace teste_az.Data
{
    public class DbContextTeste:DbContext
    {
        public DbContextTeste(DbContextOptions<DbContextTeste> options) : base(options)
        {
        }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new UsuarioMap());
           
           
        }
    }
}
