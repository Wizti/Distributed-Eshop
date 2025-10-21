using Microsoft.EntityFrameworkCore;
using OrderService.Models.DomainModels;
using OrderService.Models.EntityModels;
using OrderService.Records;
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
        public async Task<Order?> FindOrderByOrderNumber(OrderNumber orderNumber)
        {
            var order = await _cxt.Orders.Include(r => r.OrderRows).FirstOrDefaultAsync(o => o.OrderNumber == orderNumber.Value);

            return order is not null ? MapToDomain(order) : null;
        }

        public async Task<List<Order>> GetAllOrders()
        {
            var orders = await _cxt.Orders.Include(r => r.OrderRows).ToListAsync();

            return orders.Select(MapToDomain).ToList();
        }

        public async Task<List<Order>> GetOrdersByCustomerId(CustomerId customerId)
        {
            var orders = await _cxt.Orders.Where(c => c.CustomerId == customerId.Value).Include(o => o.OrderRows).ToListAsync();

            return orders.Select(MapToDomain).ToList();
        }

        public Task SaveOrder(Order order)
        {
            throw new NotImplementedException();
        }

        private static Order MapToDomain(OrderEntity entity)
            => Order.FromExisting(
                OrderNumber.FromExisting(entity.OrderNumber),
                CustomerId.FromExisting(entity.CustomerId),
                OrderStatusOptions.FromString(entity.OrderStatus),
                StockStatusOptions.FromString(entity.StockStatus),
                entity.CreatedAt,
                entity.UpdatedAt,
                entity.OrderRows.Select(r => OrderRow.Create(
                    ArticleNumber.FromExisting(r.ArticleNumber),
                    Money.Create(r.Price),
                    Quantity.Create(r.Quantity)
                    )).ToList()
                );


        private static OrderEntity MapToEntity(Order domainOrder)
        => new OrderEntity
        {
            OrderNumber = domainOrder.OrderNumber.Value,
            CustomerId = domainOrder.CustomerId.Value,
            OrderStatus = domainOrder.OrderStatus.Value,
            StockStatus = domainOrder.StockStatus.Value,
            CreatedAt = domainOrder.CreatedAt,
            UpdatedAt =  domainOrder.UpdatedAt,
            OrderRows = domainOrder.OrderRows.Select(r => new OrderRowEntity
            {
                ArticleNumber = r.ArticleNumber.Value,
                Price = r.Price.Value,
                Quantity = r.Quantity.Value
            }).ToList()
        };
    }
}
