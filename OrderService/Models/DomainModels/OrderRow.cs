using SharedLib;

namespace OrderService.Models.DomainModels
{
    public record OrderRow
    {
        public Quantity Quantity { get; set; }
        public Money Price { get; set; }
        public ArticleNumber ArticleNumber { get; set; }

        private OrderRow(ArticleNumber articleNumber, Money price, Quantity quantity)
        {
            Quantity = quantity;
            Price = price;
            ArticleNumber = articleNumber;
        }
        public static OrderRow Create(ArticleNumber articleNumber, Money price, Quantity quantity)
        {
            return new OrderRow(articleNumber, price, quantity);
        }

        public OrderRow UpdateQuantity(Quantity newQuantity)
        {            
            return this with { Quantity = newQuantity };

        }

        public OrderRow UpdatePrice(Money newPrice)
        {
            return this with { Price = newPrice };
        }
    }
}
