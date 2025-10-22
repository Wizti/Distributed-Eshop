using OrderService.Models.DTOs;
using SharedLib;

namespace OrderService.Services.HttpClients
{
    public interface IOrderApiClient
    {
        Task<StockDto?> GetStockQuantityForProduct(string articleNumber);
        Task SendOrderConfirmationToCustomer(NotificationDto dto);
    }
}
