using Microsoft.EntityFrameworkCore;

namespace Session1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Session1.Models.Category> Categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=.;Database=MVC12;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Session1.Models.Category>().HasData(
                new Session1.Models.Category { Id = 1, Name = "Aisha 1" },
                new Session1.Models.Category { Id = 2, Name = "Aisha 2 " },
                   new Session1.Models.Category { Id = 3, Name = "Aisha 3" }
            );
        }
    }
}
