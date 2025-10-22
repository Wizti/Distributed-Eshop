using OrderService.Models.DTOs;
using ProductService.Exceptions;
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

        public async Task<StockDto?> GetStockQuantityForProduct(string articleNumber)
        {
            var dto = await _client.GetFromJsonAsync<StockDto>($"api/stock/{articleNumber}");
            return dto;
        }

        public async Task SendOrderConfirmationToCustomer(NotificationDto dto)
        {
            await _client.PostAsJsonAsync("api/notifications", dto);
        }
    }
}
