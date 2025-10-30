using BlazorClient.Models.VMs;

namespace BlazorClient.Services
{
    public interface IOrderService
    {
        Task<List<OrderListVM>> GetAllOrders();
        Task<OrderVM> GetOrderByOrderNumber(string orderNumber);
        Task UpdateOrderStatus(string orderNumber, string newStatus);
        Task CreateOrder(CreateOrderVM createOrderVM);
        Task GetOrdersByCustomerId(string userId);
    }
}
