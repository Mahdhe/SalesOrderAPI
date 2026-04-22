using Microsoft.EntityFrameworkCore;
using SalesOrderAPI.Domain.Entities;

namespace SalesOrderAPI.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<SalesOrder> SalesOrders { get; set; }
        public DbSet<SalesOrderLine> SalesOrderLines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Map to exact table names in your database
            modelBuilder.Entity<Client>().ToTable("Client");
            modelBuilder.Entity<Item>().ToTable("Item");
            modelBuilder.Entity<SalesOrder>().ToTable("SalesOrder");
            modelBuilder.Entity<SalesOrderLine>().ToTable("SalesOrderLine");
        }
    }
}