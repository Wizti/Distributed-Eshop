using OrderService.Models.DomainModels;
using OrderService.Models.EntityModels;
using SharedLib;

namespace OrderService.Data
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _cxt;

        public OrderRepository(OrderDbContext cxt)
        {
            _cxt = cxt;
        }
        public Task<Order?> FindOrderByOrderNumber(OrderNumber orderNumber)
        {
            throw new NotImplementedException();
        }

        public Task<List<Order>> GetAllOrders()
        {
            throw new NotImplementedException();
        }

        public Task<List<Order>> GetOrdersByCustomerId(CustomerId customerId)
        {
            throw new NotImplementedException();
        }

        public Task SaveOrder(Order order)
        {
            throw new NotImplementedException();
        }

        private static Order MapToDomain(OrderEntity entity)
            => new Order
            {

            };
        private static OrderEntity MapToEntity(Order domainOrder)
        {
            throw new NotImplementedException();
        }
    }
}
