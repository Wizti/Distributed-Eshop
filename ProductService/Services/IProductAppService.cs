using ProductService.Models.DomainModels;
using ProductService.Models.DTOs;
using SharedLib;

namespace ProductService.Services
{
    public interface IProductAppService
    {
        Task<ProductDto> CreateProductAsync(CreateProductDto dto);
        Task<List<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByArticleNumberAsync(string articleNumber);
        Task UpdateProductAsync(string articleNumber, UpdateProductDto dto);
        Task<List<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto?> GetCategoryByPrefix(string prefix);
        Task <CategoryDto> CreateCategoryAsync(CreateCategoryDto dto);
        Task UpdateCategoryAsync(string prefix, UpdateCategoryDto dto);
        Task<List<ProductDto>> GetProductPricesForOrderAsync(ProductListDto dto);
    }
}
