using OrderService.Records;
using SharedLib;

namespace OrderService.Models.DomainModels
{
    public class Order
    {
        public OrderNumber OrderNumber { get; private set; }
        public CustomerId CustomerId { get; private set; }
        public OrderStatusOptions OrderStatus { get; private set; }
        public StockStatusOptions StockStatus { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }

        private readonly List<OrderRow> _orderRows = new();
        public IReadOnlyList<OrderRow> OrderRows => _orderRows.AsReadOnly();

        public Order() { }

        private Order(OrderNumber orderNumber, CustomerId customerId, OrderStatusOptions orderStatus, StockStatusOptions stockStatus, DateTimeOffset createdAt, DateTimeOffset updatedAt, List<OrderRow> orderRows)
        {
            OrderNumber = orderNumber;
            CustomerId = customerId;
            OrderStatus = orderStatus;
            StockStatus = stockStatus;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            _orderRows = new List<OrderRow>(orderRows);
        }

        public static Order Create(CustomerId customerId, List<OrderRow> orderRows)
        {
            return new Order(
                OrderNumber.CreateNew(),
                customerId,
                OrderStatusOptions.Pending,
                StockStatusOptions.Available,
                DateTimeOffset.UtcNow,
                DateTimeOffset.UtcNow,
                orderRows
                );
        }

        public static Order FromExisting(OrderNumber orderNumber, CustomerId customerId, OrderStatusOptions orderStatus, StockStatusOptions stockStatus, DateTimeOffset createdAt, DateTimeOffset updatedAt, List<OrderRow> orderRows)
        {
            return new Order(
                orderNumber,
                customerId,
                orderStatus,
                stockStatus,
                createdAt,
                updatedAt,
                orderRows
                );
        }

        public void AddOrderRow(OrderRow orderRow)
        {
            _orderRows.Add(orderRow);
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void RemoveOrderRow(OrderRow orderRow)
        {
            _orderRows.Remove(orderRow);
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void UpdateOrderStatus(OrderStatusOptions newStatus)
        {
            OrderStatus = newStatus;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void UpdateStockStatus(StockStatusOptions newStatus)
        {
            StockStatus = newStatus;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public decimal CalculateTotalPrice()
        {
            decimal sum = 0;
            foreach (var or in OrderRows)
            {
                sum += or.Price.Value * or.Quantity.Value;
            }
            return sum;
        }
    }
}
