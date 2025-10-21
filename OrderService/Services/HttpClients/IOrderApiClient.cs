using OrderService.Models.DTOs;

namespace OrderService.Services.HttpClients
{
    public interface IOrderApiClient
    {
        Task<StockDto?> GetStockQuantityForProduct(string articleNumber);
    }
}
