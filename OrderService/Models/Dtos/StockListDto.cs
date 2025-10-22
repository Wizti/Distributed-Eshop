using OrderService.Models.DTOs;

namespace OrderService.Models.DTOs
{
    public class StockListDto
    {
        public IReadOnlyList<StockDto> Stocks { get; set; } = [];
    }
}