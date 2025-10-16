using Microsoft.EntityFrameworkCore;
using StockService.Models.EntityModels;

namespace StockService.Data
{
    public class StockDbContext : DbContext
    {
        public StockDbContext(DbContextOptions<StockDbContext> options) : base(options)
        {
        }

        public DbSet<StockEntity> Stocks { get; set; }        
    }
}
