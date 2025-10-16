using SharedLib;

namespace ProductService.Models.DTOs
{
    public class ProductForCustomerDto
    {
        public string ArticleNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
