using ProductService.Models.DTOs;
using SharedLib;

namespace ProductService.Models.DomainModels
{
    public class Product
    {
        public ArticleNumber ArticleNumber { get; init; } = default!;
        public string Name { get; internal set; } = string.Empty;
        public string Description { get; internal set; } = string.Empty;
        public Money Price { get; internal set; } = Money.Create(0m);
        public CategoryPrefix CategoryPrefix { get; init; } = default!;

        public Product() { }

        public void ChangeName(string newName) => Name = newName;
        public void ChangeDescription(string newDescription) => Description = newDescription;
        public void ChangePrice(decimal newPrice) => Price = Money.Create(newPrice);
    }
}
