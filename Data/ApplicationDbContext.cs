using Microsoft.EntityFrameworkCore;
using bookStore.Model;

namespace bookStore
{
    public class ApplicationDbContext : DbContext
    {
         public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options) {}

        public DbSet<Category> Categories{get;set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category{ index=1, Name="Action",Order=1},
                new Category{ index=2, Name="scifi" ,Order=2},
                new Category{ index=3, Name="Fantacy" ,Order=3}
            );
            
        }

    }

    
}