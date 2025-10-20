using ProductService.Models.DTOs;

namespace ProductService.Services.HttpClients
{
    public interface IProductApiClient
    {
        Task<bool> CreateStockForNewProduct(StockDto dto);
    }
}
