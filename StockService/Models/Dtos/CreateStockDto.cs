using SharedLib;
using StockService.Models.DomainModels;

namespace StockService.Models.Dtos
{
    public class CreateStockDto : IDto<Stock, CreateStockDto>
    {
        public string ArtNumber { get; set; } = "";
        public int Amount { get; set; }

        public static CreateStockDto FromDomain(Stock domain)
        {
            return new CreateStockDto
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