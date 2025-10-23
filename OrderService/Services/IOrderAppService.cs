using OrderService.Models.DomainModels;
using OrderService.Models.Dtos;
using SharedLib;

namespace OrderService.Services
{
    public interface IOrderAppService
    {
        Task<OrderDto?> FindOrderByOrderNumber(string orderNumber);
        Task<List<OrderDto>> GetAllOrders();
        Task<List<OrderDto>> GetOrdersByUserId(string userId);
        Task CreateOrder(CreateOrderDto dto);
        Task UpdateOrder(string orderNumber, UpdateOrderDto dto);
        Task UpdateOrderStatus(string orderNumber, string status);
    }
}
