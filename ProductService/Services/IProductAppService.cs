using ProductService.Models.DTOs;

namespace ProductService.Services
{
    public interface IProductAppService
    {
        Task CreateProduct(CreateProductDto dto);
        Task<List<ProductForAdminDto>> GetAdminProducts();
        Task<List<ProductForCustomerDto>> GetCustomerProducts();
        Task UpdateProduct(UpdateProductDto dto);
    }
}
