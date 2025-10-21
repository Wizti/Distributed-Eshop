using SharedLib;

namespace OrderService.Models.DomainModels
{
    public record OrderRow(ArticleNumber ArticleNumber, Money Price, Quantity Quantity)
    {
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
