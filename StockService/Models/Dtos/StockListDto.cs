using StockService.Models.DomainModels;

namespace StockService.Models.Dtos
{
    public class StockListDto : IDto<List<Stock>, StockListDto>
    {
        public IReadOnlyList<StockDto> Stocks { get; set; } = [];
        public static StockListDto FromDomain(List<Stock> domain)
        {
            return new StockListDto
            {
                Stocks = domain.Select(StockDto.FromDomain).ToList()
            };
        }

        public List<Stock> ToDomain()
        {
            return Stocks.Select(s => s.ToDomain()).ToList();
        }
    }
}