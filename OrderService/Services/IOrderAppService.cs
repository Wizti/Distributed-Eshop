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
        Task<OrderDto> CreateOrder(CreateOrderDto dto);
        Task <OrderDto> UpdateOrder(UpdateOrderDto dto);
    }
}
