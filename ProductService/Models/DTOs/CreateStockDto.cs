
namespace StockService.Models.Dtos
{
    public class CreateStockDto
    {
        public string ArtNumber { get; set; } = "";
        public int Amount { get; set; }
    }
}