using OrderService.Data;
using OrderService.Models.Dtos;

namespace OrderService.Services
{
    public class OrderAppService : IOrderAppService
    {
        private readonly IOrderRepository _repository;

        public OrderAppService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public Task<OrderDto> CreateOrder(CreateOrderDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<OrderDto?> FindOrderByOrderNumber(string orderNumber)
        {
            throw new NotImplementedException();
        }

        public Task<List<OrderDto>> GetAllOrders()
        {
            throw new NotImplementedException();
        }

        public Task<List<OrderDto>> GetOrdersByCustomerId(string customerId)
        {
            throw new NotImplementedException();
        }

        public Task<OrderDto> UpdateOrder(UpdateOrderDto dto)
        {
            throw new NotImplementedException();
        }

        public Task UpdateOrder(string orderNumber, UpdateOrderDto dto)
        {
            throw new NotImplementedException();
        }

        public Task UpdateOrderStatus(string orderNumber, string status)
        {
            throw new NotImplementedException();
        }
    }
}
