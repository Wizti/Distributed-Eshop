using BlazorClient.Models.VMs;

namespace BlazorClient.Services
{
    public interface IProductService
    {
        Task<List<ProductVM>> GetAllProducts();
    }
}
