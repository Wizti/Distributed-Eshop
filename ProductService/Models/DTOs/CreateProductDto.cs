namespace ProductService.Models.DTOs
{
    public class CreateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string CategoryPrefix { get; set; } = string.Empty;
        public int Amount { get; set; }
    }
}
