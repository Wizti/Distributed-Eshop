using ProductService.Models.DomainModels;
using ProductService.Models.DTOs;
using ProductService.Models.EntityModels;
using SharedLib;

namespace ProductService.Data.Mappings
{
    public static class CategoryMappingExtensions
    {
        // Entity <-> Domain mapping
        public static Category ToDomain(this CategoryEntity entity) => new Category
        {
            Name = entity.Name,
            Prefix = CategoryPrefix.Create(entity.Prefix)
        };

        public static CategoryEntity ToEntity(this Category domain) => new CategoryEntity
        {
            Name = domain.Name,
            Prefix = domain.Prefix.Value
        };

        public static void MapOnto(this Category domain, CategoryEntity entity)
        {
            entity.Name = domain.Name;
            entity.Prefix = domain.Prefix.Value;
        }

        //// DTO <-> Domain mapping

        // CreateCategoryDto -> Domain
        public static Category ToDomain(this CreateCategoryDto dto) => new Category
        {
            Name = dto.Name,
            Prefix = CategoryPrefix.Create(dto.Prefix)
        };

        // Domain -> CategoryDto
        public static CategoryDto ToDto(this Category domain) => new CategoryDto
        {
            Name = domain.Name,
            Prefix = domain.Prefix.Value
        };

        // UpdateCategoryDto -> Category
        public static void MapOnto(this UpdateCategoryDto dto, Category existingCategory)
        {
            existingCategory.Name = dto.Name;
            existingCategory.Prefix = CategoryPrefix.Create(dto.Prefix);
        }
    }
}
