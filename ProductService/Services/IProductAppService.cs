using ProductService.Models.DomainModels;
using ProductService.Models.DTOs;
using SharedLib;

namespace ProductService.Services
{
    public interface IProductAppService
    {
        Task CreateProductAsync(CreateProductDto dto);
        Task<List<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByArticleNumberAsync(string articleNumber);
        Task UpdateProductAsync(string articleNumber, UpdateProductDto dto);
        Task<CategoryDto?> GetCategoryByPrefix(CategoryPrefix prefix);
        Task CreateCategoryAsync(CreateCategoryDto dto);
        Task UpdateProductAsync(string prefix, UpdateCategoryDto dto);
    }
}
