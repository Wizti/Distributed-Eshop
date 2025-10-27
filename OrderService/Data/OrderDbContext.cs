using Microsoft.EntityFrameworkCore;
using OrderService.Models.EntityModels;

namespace OrderService.Data
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<OrderEntity>(e =>
            {
                e.HasIndex(o => o.OrderNumber).IsUnique();
            });
        }

        public DbSet<OrderEntity> Orders { get; set; }
        public DbSet<OrderRowEntity> OrderRows { get; set; }
    }
}
