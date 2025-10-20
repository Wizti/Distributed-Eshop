using SharedLib;
using StockService.Models.DomainModels;

namespace StockService.Models.Dtos
{
    public class ChangeStockDto : IDto<Quantity, ChangeStockDto>
    {
        public int Amount { get; set; }
        public static ChangeStockDto FromDomain(Quantity domain)
        {
            return new ChangeStockDto
            {
                Amount = domain.Value
            };
        }

        public Quantity ToDomain()
        {
            return Quantity.Create(Amount);
        }
    }
}