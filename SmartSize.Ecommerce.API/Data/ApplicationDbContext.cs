using Microsoft.EntityFrameworkCore;
using SmartSize.Ecommerce.API.Models;

namespace SmartSize.Ecommerce.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<SizeMap> SizeMaps { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }

     
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

        }
    }
}