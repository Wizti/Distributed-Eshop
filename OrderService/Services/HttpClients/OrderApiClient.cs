using OrderService.Models.DTOs;

namespace OrderService.Services.HttpClients
{
    public class OrderApiClient : IOrderApiClient
    {
        private readonly HttpClient _client;

        public OrderApiClient(HttpClient client)
        {
            _client = client;
        }

        public async Task<StockDto?> GetStockQuantityForProduct(string articleNumber)
        {
            var dto = await _client.GetFromJsonAsync<StockDto>($"api/stock/{articleNumber}");
            return dto;
        }
    }
}
