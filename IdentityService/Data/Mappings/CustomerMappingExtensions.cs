using IdentityService.Models.DomainModels;
using IdentityService.Models.EntityModels;
using SharedLib;

namespace IdentityService.Data.Mappings
{
    public static class CustomerMappingExtensions
    {
        // Entity <-> Domain mapping
        public static Customer ToDomain(this CustomerEntity entity) => new Customer
        {

        };

        public static CustomerEntity ToEntity(this Customer domain) => new CustomerEntity
        {

        };

        public static void MapOnto(this Customer domain, CustomerEntity entity)
        {

        }

        //// DTO <-> Domain mapping

        // CreateProductDto -> Domain
        //public static Product ToDomain(this CreateProductDto dto) => new Product
        //{
        //    ArticleNumber = ArticleNumber.CreateNew(dto.CategoryPrefix),
        //    Name = dto.Name,
        //    Description = dto.Description,
        //    Price = Money.Create(dto.Price),
        //    CategoryPrefix = CategoryPrefix.Create(dto.CategoryPrefix)
        //};

        //// UpdateProductDto -> Domain
        //public static void MapOnto(this UpdateProductDto dto, Product existingProduct)
        //{
        //    existingProduct.ChangeName(dto.Name);
        //    existingProduct.ChangeDescription(dto.Description);
        //    existingProduct.ChangePrice(dto.Price);
        //}

        //// Domain -> ProductDto 
        //public static ProductDto ToDto(this Product domain) => new ProductDto
        //{
        //    ArticleNumber = domain.ArticleNumber.Value,
        //    Name = domain.Name,
        //    Description = domain.Description,
        //    Price = domain.Price.Value,
        //    CategoryName = domain.CategoryPrefix.Value
        //};
    }
}
