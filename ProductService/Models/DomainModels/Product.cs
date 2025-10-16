using SharedLib;

namespace ProductService.Models.DomainModels
{
    public class Product
    {
        public ArticleNumber ArticleNumber { get; init; } = default!;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Money Price { get; set; } = Money.Create(0m);

        public Product()
        {
            
        }
    }
}
