using CoffeeShopManagement.Models;
using System.Data.Entity;

namespace CoffeeShopManagement.Data
{
    public class CoffeeDbContext : DbContext
    {
        public CoffeeDbContext() : base("name=CoffeeDbContext") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}