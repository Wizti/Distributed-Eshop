using ProductService.Models.DomainModels;
using ProductService.Models.DTOs;
using ProductService.Models.EntityModels;
using SharedLib;
using System.Runtime.CompilerServices;

namespace ProductService.Data.Mappings
{
    public static class ProductMappingExtensions
    {
        // Entity <-> Domain mapping
        public static Product ToDomain(this ProductEntity entity) => new Product
        {
            ArticleNumber = ArticleNumber.FromExisting(entity.ArticleNumber),
            Name = entity.Name,
            Description = entity.Description,
            Price = Money.Create(entity.Price),
            CategoryPrefix = CategoryPrefix.Create(entity.CategoryPrefix)
        };

        public static ProductEntity ToEntity(this Product domain) => new ProductEntity
        {
            ArticleNumber = domain.ArticleNumber.Value,
            Name = domain.Name,
            Description = domain.Description,
            Price = domain.Price.Value,
            CategoryPrefix = domain.CategoryPrefix.Value
            
        };

        public static void MapOnto(this Product domain, ProductEntity entity)
        {
            entity.Price = domain.Price.Value;
            entity.Name = domain.Name;
            entity.Description = domain.Description;
        }

        //// DTO <-> Domain mapping

        // CreateProductDto -> Domain
        public static Product ToDomain(this CreateProductDto dto) => new Product
        {
            ArticleNumber = ArticleNumber.CreateNew(dto.CategoryPrefix),
            Name = dto.Name,
            Description = dto.Description,
            Price = Money.Create(dto.Price),
            CategoryPrefix = CategoryPrefix.Create(dto.CategoryPrefix)
        };

        // UpdateProductDto -> Domain
        public static void MapOnto(this UpdateProductDto dto, Product existingProduct)
        {
            existingProduct.ChangeName(dto.Name);
            existingProduct.ChangeDescription(dto.Description);
            existingProduct.ChangePrice(dto.Price);
        }

        // Domain -> ProductDto 
        public static ProductDto ToDto(this Product domain) => new ProductDto
        {
            ArticleNumber = domain.ArticleNumber.Value,
            Name = domain.Name,
            Description = domain.Description,
            Price = domain.Price.Value,
            CategoryName = domain.CategoryPrefix.Value
        };
    }
}
