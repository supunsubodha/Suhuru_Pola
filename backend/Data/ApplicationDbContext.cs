using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Backend.Models;

namespace Backend.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Stock> Stocks => Set<Stock>();
        public DbSet<Bid> Bids => Set<Bid>();
        public DbSet<Order> Orders => Set<Order>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Stock>().Property(s => s.QuantityAvailable).HasPrecision(18, 2);
            builder.Entity<Stock>().Property(s => s.PricePerUnit).HasPrecision(18, 2);
            builder.Entity<Bid>().Property(b => b.Quantity).HasPrecision(18, 2);
            builder.Entity<Bid>().Property(b => b.PricePerUnit).HasPrecision(18, 2);
            builder.Entity<Order>().Property(o => o.Quantity).HasPrecision(18, 2);
            builder.Entity<Order>().Property(o => o.UnitPrice).HasPrecision(18, 2);
            builder.Entity<Order>().Property(o => o.TotalPrice).HasPrecision(18, 2);
        }
    }
}