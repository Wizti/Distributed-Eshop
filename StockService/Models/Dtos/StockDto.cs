using SharedLib;
using StockService.Models.DomainModels;

namespace StockService.Models.Dtos
{
    public class StockDto : IDto<Stock, StockDto>
    {
        public string ArtNumber { get; set; } = "";
        public int Amount { get; set; }
        public static StockDto FromDomain(Stock domain)
        {
            return new StockDto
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