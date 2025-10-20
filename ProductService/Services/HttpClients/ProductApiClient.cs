using ProductService.Models.DTOs;

namespace ProductService.Services.HttpClients
{
    public class ProductApiClient : IProductApiClient
    {
        private readonly HttpClient _httpClient;

        public ProductApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> CreateStockForNewProduct(StockDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/stock", dto);
            return response.IsSuccessStatusCode ? true : false;
        }
    }
}
