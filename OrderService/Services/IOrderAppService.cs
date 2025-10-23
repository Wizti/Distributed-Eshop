using OrderService.Models.DomainModels;
using OrderService.Models.Dtos;
using SharedLib;

namespace OrderService.Services
{
    public interface IOrderAppService
    {
        Task<OrderDto?> FindOrderByOrderNumber(string orderNumber);
        Task<List<OrderDto>> GetAllOrders();
        Task<List<OrderDto>> GetOrdersByCustomerId(string customerId);
        Task CreateOrder(CreateOrderDto dto);
        Task<bool> UpdateOrderStatus(string orderNumber, string status);
    }
}
