using BlazorClient.Models.DTOs;
using BlazorClient.Models.VMs;
using BlazorClient.Services.Base;
using System.Net.Http.Json;

namespace BlazorClient.Services
{
    public class ProductService : IProductService
    {
        private readonly IClient _client;

        public ProductService(IClient client)
        {
            _client = client;
        }

        public async Task<List<ProductListVM>> GetProducts()
        {
            var response = await _client.GetAsync("api/products");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Could not retrieve products.");
            }

            var dto =  await response.Content.ReadFromJsonAsync<List<ProductDto>>();

            var productVMs = dto != null ? dto.Select(p => new ProductListVM
            {
                ArticleNumber = p.ArticleNumber,
                Name = p.Name,
                Price = p.Price,
                CategoryName = p.CategoryName
            }).ToList()
            : new List<ProductListVM>();

            return productVMs;
        }

        public async Task<ProductVM> GetProductByArticleNumber(string articleNumber)
        {
            var response = await _client.GetAsync($"api/products/{articleNumber}");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Could not retrieve product with article number {articleNumber}.");
            }
            return await response.Content.ReadFromJsonAsync<ProductVM>() ?? new();
        }

        public async Task CreateProduct(CreateProductVM createProductVM)
        {
            var dto = new CreateProductDto
            {
                Name = createProductVM.Name,
                Description = createProductVM.Description,
                Price = createProductVM.Price,
                CategoryPrefix = createProductVM.CategoryPrefix,
                Amount = createProductVM.Amount
            };

            var response = await _client.PostAsync("api/products", dto);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Could not create product.");
            }
        }

        public async Task UpdateProduct(string articleNumber, UpdateProductVM updateProductVM)
        {
            var dto = new UpdateProductDto
            {
                Name = updateProductVM.Name,
                Description = updateProductVM.Description,
                Price = updateProductVM.Price               
                
            };
            var response = await _client.PutAsync($"api/products/{articleNumber}", dto);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Could not update product with article number {articleNumber}.");
            }
        }
    }
}
