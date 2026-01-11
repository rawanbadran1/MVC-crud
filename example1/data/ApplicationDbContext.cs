using Microsoft.EntityFrameworkCore;

namespace example1.data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Models.category> categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=.;Database=mvc13;Trusted_connection=True;TrustServerCertificate=True");
        }
    }
}
