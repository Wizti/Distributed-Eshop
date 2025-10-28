namespace BlazorClient.Models.DTOs
{
    internal class CreateOrderRowDto
    {
        public string ArticleNumber { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}