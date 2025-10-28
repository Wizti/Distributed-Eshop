namespace BlazorClient.Models.VMs
{
    public class OrderRowVM
    {
        public string ArticleNumber { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}