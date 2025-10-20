using OrderService.Constants;

namespace OrderService.Models.EntityModels
{
    public class OrderEntity
    {
        public int Id { get; set; }
        public string OrderNumer { get; set; } = "";
        public string CustomerId { get; set; } = "";

        public string OrderStatus { get; set; } = OrderStatusOptions.Pending;
        public string StockStatus { get; set; } = StockStatusOptions.Available;

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset CompletedAt { get; set; }
        public List<OrderRowEntity> OrderRows { get; set; } = new();

        public OrderEntity() { }
    }
}
