using IdentityService.Models.DomainModels;
using IdentityService.Models.EntityModels;
using SharedLib;
using System.IO;

namespace IdentityService.Data.Mappings
{
    public static class CustomerMappingExtensions
    {
        // Entity <-> Domain mapping
        public static Customer ToDomain(this CustomerEntity entity) => 
            Customer.FromExisting(
                    UserId.FromExisting(entity.UserDomainId),
                    Email.Create(entity.Email!),
                    Address.Create(entity.Street, entity.PostalCode, entity.City),
                    FullName.Create(entity.FirstName, entity.LastName),
                    PhoneNumber.Create(entity.PhoneNumber!)
                );
        

        //public static CustomerEntity ToEntity(this Customer domain) => new CustomerEntity
        //{
        //    FirstName = domain.FullName.FirstName,
        //    LastName = domain.FullName.LastName,
        //    Street = domain.Address.Street,
        //    PostalCode = domain.Address.PostalCode,
        //    City = domain.Address.City,
        //    PhoneNumber = domain.PhoneNumber.Value,
        //    Email = domain.Email.Value,
        //    UserDomainId = domain.UserDomainId.Value,  
        //};

        public static void MapOnto(this Customer domain, CustomerEntity entity)
        {
            entity.FirstName = domain.FullName.FirstName;
            entity.LastName = domain.FullName.LastName;
            entity.Street = domain.Address.Street;
            entity.PostalCode = domain.Address.PostalCode;
            entity.City = domain.Address.City;
            entity.PhoneNumber = domain.PhoneNumber.Value;
            entity.Email = domain.Email.Value;
            entity.UserDomainId = domain.UserDomainId.Value;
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
