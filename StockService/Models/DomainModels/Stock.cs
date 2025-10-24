using SharedLib;

namespace StockService.Models.DomainModels
{
    public class Stock
    {
        public ArticleNumber ArticleNumber { get; set; } = default!;
        public Quantity Quantity { get; set; } = default!;

        public Stock() { }

        public Stock(ArticleNumber articleNumber, Quantity quantity)
        {
            ArticleNumber = articleNumber;
            Quantity = quantity;
        }

        public Stock Increase(Quantity amount) 
            => new Stock(ArticleNumber, Quantity.Create(Quantity.Value + amount.Value));

        public Stock Decrease(Quantity amount)
        {
            if(Quantity.Value - amount.Value < 0)
            {
                throw new InvalidOperationException("Cannot decrease stock below zero");
            }

            return new Stock(ArticleNumber, Quantity.Create(Quantity.Value - amount.Value));
        }
    }
}
