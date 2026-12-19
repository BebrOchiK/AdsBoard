using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Board.Models;
using Board.Models;
namespace Board.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Advertisement> Advertisements { get; set; }
        public DbSet<Category> Categories { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics" },
                new Category { Id = 2, Name = "Computers" },
                new Category { Id = 3, Name = "Cars" }
            );
            modelBuilder.Entity<Advertisement>().HasOne(a => a.User).WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Advertisement>().HasOne(a => a.Category).WithMany(c => c.Advertisements).HasForeignKey(a => a.CategoryId).OnDelete(DeleteBehavior.Cascade);

        }
    }
}
