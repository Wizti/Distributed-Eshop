using OrderService.Models.DomainModels;

namespace OrderService.Models.Dtos
{
    public class OrderRowDto
    {
        public string ArticleNumber { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public static OrderRowDto FromDomain(OrderRow domain)
        {
            return new OrderRowDto
            {
                ArticleNumber = domain.ArticleNumber.Value,
                Price = domain.Price.Value,
                Quantity = domain.Quantity.Value
            };
        }
    }
}
