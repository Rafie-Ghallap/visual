using Microsoft.EntityFrameworkCore;

namespace MVC_CRUD.Models.Database
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(

                new Product
                {
                    Id = 1,
                    Name = "Dell Laptop",
                    Brand = "Dell",
                    Price = 1000,
                    Description = "High-performance laptop",
                    Stock = 10,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    Id = 2,
                    Name = "HP Laptop",
                    Brand = "HP",
                    Price = 800,
                    Description = "Budget-friendly laptop",
                    Stock = 15,
                    CreatedAt = new DateTime(2024, 1, 2)
                },
                new Product
                {
                    Id = 3,
                    Name = "Lenovo Laptop",
                    Brand = "Lenovo",
                    Price = 1200,
                    Description = "Powerful laptop",
                    Stock = 5,
                    CreatedAt = new DateTime(2024, 1, 3)
                },
                new Product
                {
                    Id = 4,
                    Name = "MacBook",
                    Brand = "Apple",
                    Price = 1500,
                    Description = "Premium laptop",
                    Stock = 8,
                    CreatedAt = new DateTime(2024, 1, 4)
                },
                new Product
                {
                    Id = 5,
                    Name = "Samsung Laptop",
                    Brand = "Samsung",
                    Price = 900,
                    Description = "Affordable laptop",
                    Stock = 12,
                    CreatedAt = new DateTime(2024, 1, 5)
                }
            );
        }
    }
}