using OrderService.Records;

namespace OrderService.Models.EntityModels
{
    public class OrderEntity
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = "";
        public string CustomerId { get; set; } = "";

        public string OrderStatus { get; set; } = "";
        public string StockStatus { get; set; } = "";

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
        public List<OrderRowEntity> OrderRows { get; set; } = new();

        public OrderEntity() { }
    }
}
