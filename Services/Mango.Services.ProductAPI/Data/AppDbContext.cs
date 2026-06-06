
using Mango.Services.ProductAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace Mango.Services.ProductAPI.Data
{
      public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
      {

      public DbSet<Product> Product{ get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

          modelBuilder.Entity<Product>().HasData(new Product
          {
              ProductId = 1,
              Name =  "Samosa",
              Price = 15,
              Description = " Quisque vel lacus ac magna, vehicula sagittis ut non lacus.<br> Vestibulum arcu turpis, maximus malesuada neque. Phasellus commodo cursus pretium.",
              CategoryName = "Appetizer", 
              ImageUrl = "https://placehold.co/603x403"
          });

          modelBuilder.Entity<Product>().HasData(new Product
          {
              ProductId = 2,
              Name =  "Paneer tikka",
              Price = 13.99,
              Description = " Quisque vel lacus ac magna, vehicula sagittis ut non lacus.<br> Vestibulum arcu turpis, maximus malesuada neque. Phasellus commodo cursus pretium.",
              CategoryName = "Appetizer", 
              ImageUrl = "https://placehold.co/602x402"
          });

          modelBuilder.Entity<Product>().HasData(new Product
          {
              ProductId = 3,
              Name =  "Sweet Pie",
              Price = 10.99,
              Description = " Quisque vel lacus ac magna, vehicula sagittis ut non lacus.<br> Vestibulum arcu turpis, maximus malesuada neque. Phasellus comodo cursus pretium.",
              CategoryName = "Dessert", 
              ImageUrl = "https://placehold.co/601x401"
          });

          modelBuilder.Entity<Product>().HasData(new Product
          {
              ProductId = 4,
              Name =  "Pav Bhaji",
              Price = 15,
              Description = " Quisque vel lacus ac magna, vehicula sagittis ut non lacus.<br> Vestibulum arcu turpis, maximus malesuada neque. Phasellus comodo cursus pretium.",
              CategoryName = "Entree", 
              ImageUrl = "https://placehold.co/600x400"
          });

        }
      
      }
}