using OrderService.Models.DomainModels;
using OrderService.Records;
using SharedLib;

namespace OrderService.Models.Dtos
{
    public class OrderDto
    {
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerId { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public string OrderStatus { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
        public List<OrderRowDto> OrderRows { get; set; } = [];

        public static OrderDto FromDomain(Order domain)
        {
            return new OrderDto
            {
                OrderNumber = domain.OrderNumber.Value,
                CustomerId = domain.CustomerId.Value,
                TotalPrice = domain.CalculateTotalPrice(),
                OrderStatus = domain.OrderStatus.Value,
                CreatedAt = domain.CreatedAt,
                UpdatedAt = domain.UpdatedAt,
                OrderRows = domain.OrderRows.Select(or => new OrderRowDto
                {
                    ArticleNumber = or.ArticleNumber.Value,
                    Price = or.Price.Value,
                    Quantity = or.Quantity.Value
                }).ToList()
            };
        }
    }
}
