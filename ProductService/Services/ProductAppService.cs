using ProductService.Data;
using ProductService.Data.Mappings;
using ProductService.Exceptions;
using ProductService.Models.DomainModels;
using ProductService.Models.DTOs;
using SharedLib;

namespace ProductService.Services
{
    public class ProductAppService : IProductAppService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductAppService(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task CreateProductAsync(CreateProductDto dto)
        {
            var product = dto.ToDomain();
            await _productRepository.SaveAsync(product);
        }

        public async Task<List<ProductDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllProductsAsync();
            var productsDto = products.Select(p => p.ToDto()).ToList();
            return productsDto;
        }

        public async Task<ProductDto?> GetProductByArticleNumberAsync(string articleNumber)
        {
            var product = await _productRepository.GetByArticleNumberAsync(ArticleNumber.FromExisting(articleNumber));
            if (product == null)
                throw new NotFoundException($"Product with article number {articleNumber} does not exist.");
            var productDto = product.ToDto();

            var categoryName = await _categoryRepository.GetCategoryNameByPrefixAsync(product.CategoryPrefix);
            if (categoryName == null)
                throw new NotFoundException($"Category with category prefix {product.CategoryPrefix.Value} does not exist.");

            return productDto;
        }

        public async Task UpdateProductAsync(string articleNumber, UpdateProductDto dto)
        {
            var product = await _productRepository.GetByArticleNumberAsync(ArticleNumber.FromExisting(articleNumber));
            if (product == null)
                throw new NotFoundException($"Product with article number {articleNumber} does not exist.");
            dto.MapOnto(product);
            await _productRepository.SaveAsync(product);
        }



        public async Task<CategoryDto?> GetCategoryByPrefix(CategoryPrefix prefix)
        {
            var category = await _categoryRepository.GetByCategoryPrefixAsync(prefix);
            if (category == null)
                throw new NotFoundException($"Category with category prefix {prefix} does not exist.");
            var categoryDto = category.ToDto();
            return categoryDto;
        }

        public async Task CreateCategoryAsync(CreateCategoryDto dto)
        {
            var prefix = CategoryPrefix.Create(dto.Prefix);
            if (await CategoryPrefixExists(prefix))
                throw new DuplicateCategoryException($"A category with prefix {dto.Prefix} already exists.");

            var category = dto.ToDomain();
            await _categoryRepository.SaveAsync(category);
        }

        public async Task UpdateProductAsync(string prefix, UpdateCategoryDto dto)
        {
            var category = await _categoryRepository.GetByCategoryPrefixAsync(CategoryPrefix.Create(prefix));
            if (category == null)
                throw new NotFoundException($"Category with category prefix {prefix} does not exist.");

            dto.MapOnto(category);
            await _categoryRepository.SaveAsync(category);
        }

        private async Task<bool> CategoryPrefixExists(CategoryPrefix prefix)
        {
            var category = await _categoryRepository.GetByCategoryPrefixAsync(prefix);
            return category != null;
        }
    }
}
