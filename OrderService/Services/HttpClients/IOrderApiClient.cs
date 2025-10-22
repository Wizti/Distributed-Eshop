using OrderService.Models.DTOs;
using SharedLib;

namespace OrderService.Services.HttpClients
{
    public interface IOrderApiClient
    {
        Task<List<StockDto>> GetStockQuantityForProducts(ProductListDto dto);
        Task<List<ProductDto>> GetPricesFromProductList(ProductListDto dto);
        Task SendOrderConfirmationToCustomer(NotificationDto dto);
    }
}
