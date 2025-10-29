using ProductService.Data;
using ProductService.Data.Mappings;
using ProductService.Exceptions;
using ProductService.Models.DomainModels;
using ProductService.Models.DTOs;
using ProductService.Services.HttpClients;
using SharedLib;

namespace ProductService.Services
{
    public class ProductAppService : IProductAppService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductApiClient _client;
        private readonly ILogger<ProductAppService> _logger;

        public ProductAppService(IProductRepository productRepository, ICategoryRepository categoryRepository, IProductApiClient client, ILogger<ProductAppService> logger)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _client = client;
            _logger = logger;
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
        {
            var category = await _categoryRepository.GetByCategoryPrefixAsync(CategoryPrefix.Create(dto.CategoryPrefix));
            if (category == null)
                throw new NotFoundException($"Category with category prefix {dto.CategoryPrefix} does not exist.");

            var product = dto.ToDomain();
            await _productRepository.SaveAsync(product);

            var productDto = product.ToDto();
            productDto.CategoryName = category.Name;

            var stockDto = new StockDto
            {
                ArtNumber = productDto.ArticleNumber,
                Amount = dto.Amount
            };

            _logger.LogInformation($"CREATING STOCK IN STOCKSERVICE... -> ArtNr: {stockDto.ArtNumber} Amount: {stockDto.Amount}");
            await _client.CreateStockForNewProduct(stockDto);
            return productDto;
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

        public async Task<List<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllCategoriesAsync();
            var categoriesDto = categories.Select(c => c.ToDto()).ToList();
            return categoriesDto;
        }

        public async Task<CategoryDto?> GetCategoryByPrefix(string prefix)
        {
            var category = await _categoryRepository.GetByCategoryPrefixAsync(CategoryPrefix.Create(prefix));
            if (category == null)
                throw new NotFoundException($"Category with category prefix {prefix} does not exist.");
            var categoryDto = category.ToDto();
            return categoryDto;
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto)
        {
            var prefix = CategoryPrefix.Create(dto.Prefix);
            if (await CategoryPrefixExists(prefix))
                throw new DuplicateCategoryException($"Category with category prefix {dto.Prefix} already exists.");

            var category = dto.ToDomain();
            await _categoryRepository.SaveAsync(category);

            var categoryDto = category.ToDto();
            return categoryDto;
        }

        public async Task UpdateCategoryAsync(string prefix, UpdateCategoryDto dto)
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

        public async Task<List<ProductDto>> GetProductPricesForOrderAsync(ProductListDto dto)
        {
            var articleNumberList = dto.ArticleNumbers.Select(an => ArticleNumber.FromExisting(an)).ToList();
            var products = await _productRepository.GetProductsFromList(articleNumberList);

            var productListDto = products.Select(p => p.ToDto()).ToList();

            if (productListDto.Count() == 0)
                throw new NotFoundException("No products matches articlenumbers in list.");

            return productListDto;
        }
    }
}
