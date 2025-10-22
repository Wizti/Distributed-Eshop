using OrderService.Models.DTOs;
using SharedLib;

namespace OrderService.Services.HttpClients
{
    public interface IOrderApiClient
    {
        Task<StockListDto?> GetStockQuantityForProducts(ProductListDto dto);
        Task<List<ProductDto>> GetPricesFromProductList(ProductListDto dto);
        Task SendOrderConfirmationToCustomer(NotificationDto dto);
        Task DecreaseStockQuantities(StockListDto dto);
    }
}
