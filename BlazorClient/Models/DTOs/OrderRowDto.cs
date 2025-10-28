namespace BlazorClient.Models.DTOs
{
    public class OrderRowDto
    {
        public string ArticleNumber { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}