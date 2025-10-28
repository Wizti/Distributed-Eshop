using BlazorClient.Models.VMs;

namespace BlazorClient.Services
{
    public interface IProductService
    {
        Task<List<ProductVM>> GetProducts();
        Task CreateProduct(CreateProductVM createProductVM);
        Task<ProductVM> GetProductByArticleNumber(string articleNumber);
        Task UpdateProduct(string articleNumber, UpdateProductVM updateProductVM);
    }
}
