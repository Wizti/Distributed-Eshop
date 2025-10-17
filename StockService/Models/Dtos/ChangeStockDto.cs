using SharedLib;
using StockService.Models.DomainModels;

namespace StockService.Models.Dtos
{
    public class ChangeStockDto : IDto<Stock, ChangeStockDto>
    {
        public string ArtNumber { get; set; } = "";
        public int Amount { get; set; }
        public static ChangeStockDto FromDomain(Stock domain)
        {
            return new ChangeStockDto
            {
                ArtNumber = domain.ArticleNumber.Value,
                Amount = domain.Quantity.Value
            };
        }

        public Stock ToDomain()
        {
            return new Stock(
                ArticleNumber.FromExisting(ArtNumber),
                Quantity.Create(Amount)
                );
        }
    }
}