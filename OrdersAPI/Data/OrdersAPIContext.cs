using Microsoft.EntityFrameworkCore;

namespace OrdersAPI.Data
{
    public class OrdersAPIContext : DbContext
    {
        public OrdersAPIContext(DbContextOptions<OrdersAPIContext> options)
            : base(options) { }

        public DbSet<Orders> Orders { get; set; } = default!;
        public DbSet<Product> Products { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Fix precision/scale pour la colonne Price
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)"); // ou .HasPrecision(18,2) avec EF Core 6+
        }
    }
}
