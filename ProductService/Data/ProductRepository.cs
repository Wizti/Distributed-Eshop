using Microsoft.EntityFrameworkCore;
using ProductService.Data.Mappings;
using ProductService.Models.DomainModels;
using ProductService.Models.EntityModels;
using SharedLib;

namespace ProductService.Data
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDbContext _ctx;

        public ProductRepository(ProductDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<Product?> GetByArticleNumberAsync(ArticleNumber articleNumber)
        {
            var entity = await _ctx.Products.FirstOrDefaultAsync(p => p.ArticleNumber == articleNumber.Value);
            if (entity == null) return null;
            var model = entity.ToDomain();
            return model;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            var entities = await _ctx.Products.ToListAsync();
            var models = entities.Select(e => e.ToDomain()).ToList();
            return models;
        }

        public async Task SaveAsync(Product model)
        {
            var existingEntity = await _ctx.Products.FirstOrDefaultAsync(p => p.ArticleNumber == model.ArticleNumber.Value);

            if (existingEntity == null)
            {
                var newEntity = model.ToEntity();
                await _ctx.AddAsync(newEntity);
            }
            else
            {
                model.MapOnto(existingEntity);
            }
            await _ctx.SaveChangesAsync();
        }
    }
}
