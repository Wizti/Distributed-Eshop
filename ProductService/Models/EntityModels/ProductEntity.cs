namespace ProductService.Models.EntityModels
{
    public class ProductEntity
    {
        public int Id { get; set; }
        public string ArticleNumber { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public CategoryEntity Category { get; set; } = default!;

        public ProductEntity()
        {
            
        }
    }
}
