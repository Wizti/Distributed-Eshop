namespace BlazorClient.Models.VMs
{
    public class ProductListVM
    {
        public string ArticleNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;        
        public decimal Price { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
