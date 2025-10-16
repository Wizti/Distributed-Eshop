using ProductService.Models.DomainModels;
using ProductService.Models.EntityModels;
using SharedLib;

namespace ProductService.Data.Mappings
{
    public static class ProductMappingExtensions
    {
        public static Product ToDomain(this ProductEntity entity) => new Product
        {
            ArticleNumber = ArticleNumber.FromExisting(entity.ArticleNumber),
            Name = entity.Name,
            Description = entity.Description,
            Price = Money.Create(entity.Price)
        };

        public static ProductEntity ToEntity(this Product model) => new ProductEntity
        {
            ArticleNumber = model.ArticleNumber.Value,
            Name = model.Name,
            Description = model.Description,
            Price = model.Price.Value
        };

        public static void MapOnto(this Product model, ProductEntity entity)
        {
            entity.Price = model.Price.Value;
            entity.Name = model.Name;
            entity.Description = model.Description;
        }
    }
}
