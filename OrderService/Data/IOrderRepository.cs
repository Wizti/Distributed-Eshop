using OrderService.Models.DomainModels;
using SharedLib;

namespace OrderService.Data
{
    public interface IOrderRepository
    {
        Task<Order?> FindOrderByOrderNumber(OrderNumber orderNumber);
        Task<List<Order>> GetAllOrders();
        Task<List<Order>> GetOrdersByCustomerId(CustomerId customerId);
        Task SaveOrder(Order order);
    }
}
