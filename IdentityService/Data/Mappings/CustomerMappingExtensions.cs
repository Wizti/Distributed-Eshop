using IdentityService.Models.DomainModels;
using IdentityService.Models.DTOs;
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


        public static CustomerEntity ToEntity(this Customer domain) => new CustomerEntity
        {
            FirstName = domain.FullName.FirstName,
            LastName = domain.FullName.LastName,
            Street = domain.Address.Street,
            PostalCode = domain.Address.PostalCode,
            City = domain.Address.City,
            PhoneNumber = domain.PhoneNumber.Value,
            Email = domain.Email.Value,
            UserDomainId = domain.UserDomainId.Value,
        };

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

        // RegisterDto -> Domain 
        public static Customer ToDomain(this RegisterDto dto) => Customer.CreateNew
        (
            Email.Create(dto.Email),
            Address.Create(dto.Street, dto.PostalCode, dto.City),
            FullName.Create(dto.FirstName, dto.LastName),
            PhoneNumber.Create(dto.PhoneNumber)
        );

        // UpdateCustomerDto -> Domain 
        public static void MapOnto(this UpdateCustomerDto dto, Customer domain)
        {
            var fullName = FullName.Create(dto.FirstName, dto.LastName);
            var phoneNumber = PhoneNumber.Create(dto.PhoneNumber);
            var address = Address.Create(dto.Street, dto.PostalCode, dto.City);

            domain.ChangeFullName(fullName);
            domain.ChangePhoneNumber(phoneNumber);
            domain.ChangeAddress(address);
        }
        // Domain -> CustomerDto
        public static CustomerDto ToDto(this Customer domain) => new CustomerDto
        {
            
        };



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
