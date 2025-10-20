namespace ProductService.Models.DTOs
{
    public class StockDto
    {
        public string ArticleNumber { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
