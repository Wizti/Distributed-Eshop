using Azure;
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

        public async Task DecreaseStockQuantities(StockListDto dto)
        {
            var response = await _client.PutAsJsonAsync("api/stock/decrease", dto);
            if (!response.IsSuccessStatusCode)
                throw new Exception("Something went wrong when updating stock quantity of one or more products in the order.");
        }

        public async Task<List<ProductDto>> GetPricesFromProductList(ProductListDto dto)
        {
            var response = await _client.PostAsJsonAsync($"api/products/pricesfororder", dto);
            if (!response.IsSuccessStatusCode)
                throw new Exception("Something went wrong when fetching products from ProductService.");
            var list = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
            return list ?? new List<ProductDto>();
        }

        public async Task<StockListDto?> GetStockQuantityForProducts(ProductListDto dto)
        {
            var response = await _client.PostAsJsonAsync($"api/stock/selected", dto);
            var stockListDto = await response.Content.ReadFromJsonAsync<StockListDto>();
            return stockListDto;
        }

        public async Task SendOrderConfirmationToCustomer(NotificationDto dto)
        {
            await _client.PostAsJsonAsync("api/notifications", dto);
        }
    }
}