using Microsoft.EntityFrameworkCore;
using Individual_project_3_EL.Models;

namespace Individual_project_3_EL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Client> Clients { get; set; }

        public DbSet<Supplier> Suppliers { get; set; }

        public DbSet<Material> Materials { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<Bom> Boms { get; set; }

        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<MaterialStock> MaterialStocks { get; set; }
        public DbSet<FinishedGoodStock> FinishedGoodStocks { get; set; }
    }
}