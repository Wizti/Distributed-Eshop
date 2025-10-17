namespace StockService.Models.EntityModels
{
    public class StockEntity
    {
        public int Id { get; set; }
        public string ArticleNumber { get; set; } = "";
        public int Quantity { get; set; }
    }
}
