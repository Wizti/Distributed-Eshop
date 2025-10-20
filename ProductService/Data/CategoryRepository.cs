using Microsoft.EntityFrameworkCore;
using ProductService.Data.Mappings;
using ProductService.Models.DomainModels;
using SharedLib;

namespace ProductService.Data
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ProductDbContext _ctx;

        public CategoryRepository(ProductDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            var entities = await _ctx.Categories.ToListAsync();
            var models = entities.Select(c => c.ToDomain()).ToList();
            return models;
        }

        public async Task<Category?> GetByCategoryPrefixAsync(CategoryPrefix categoryPrefix)
        {
            var entity = await _ctx.Categories.FirstOrDefaultAsync(c => c.Prefix == categoryPrefix.Value);
            if (entity == null) return null;
            var model = entity.ToDomain();
            return model;
        }

        public async Task<string?> GetCategoryNameByPrefixAsync(CategoryPrefix categoryPrefix)
        {
            var prefix = categoryPrefix.Value;
            var name = await _ctx.Categories
                .Where(c => c.Prefix == prefix)
                .Select(c => c.Name)
                .FirstOrDefaultAsync();
            return name;
        }

        public async Task SaveAsync(Category model)
        {
            var existingEntity = await _ctx.Categories.FirstOrDefaultAsync(c => c.Prefix == model.Prefix.Value);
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
