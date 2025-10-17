using ProductService.Models.DomainModels;
using SharedLib;

namespace ProductService.Data
{
    public interface ICategoryRepository
    {
        Task<Category?> GetByCategoryPrefixAsync(CategoryPrefix categoryPrefix);
        Task<string?> GetCategoryNameByPrefixAsync(CategoryPrefix categoryPrefix);
        Task<List<Category>> GetAllCategoriesAsync();
        Task SaveAsync(Category category);
    }
}
