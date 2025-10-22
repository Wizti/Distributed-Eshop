using OrderService.Models.DTOs;
using SharedLib;

namespace OrderService.Services.HttpClients
{
    public class OrderApiClient : IOrderApiClient
    {
        private readonly HttpClient _client;

        public OrderApiClient(HttpClient client)
        {
            _client = client;
        }

        public async Task<List<ProductDto>> GetPricesFromProductList(ProductListDto dto)
        {
            var response = await _client.PostAsJsonAsync("api/products/pricesfororder", dto);
            if (!response.IsSuccessStatusCode)
                throw new Exception("Something went wrong when fetching products from ProductService.");
            var list = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
            return list ?? new List<ProductDto>();
        }

        public async Task<List<StockDto>> GetStockQuantityForProducts(ProductListDto dto)
        { 
            var list = await _client.GetFromJsonAsync<List<StockDto>>($"api/stock/selected");
            return list ?? new List<StockDto>();
        }

        public async Task SendOrderConfirmationToCustomer(NotificationDto dto)
        {
            await _client.PostAsJsonAsync("api/notifications", dto);
        }
    }
}
