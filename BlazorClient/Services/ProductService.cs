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

        public async Task<List<ProductVM>> GetAllProducts()
        {
            var response = await _client.GetProducts("api/products");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Fel vid hämtning av producter");
            }
            return await response.Content.ReadFromJsonAsync<List<ProductVM>>() ?? new();

        }
    }
}
