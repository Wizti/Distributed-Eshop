using BlazorClient.Models.VMs;
using BlazorClient.Services.Base;

namespace BlazorClient.Services
{
    public class ProductService
    {
        private readonly IClient _client;

        public ProductService(IClient client)
        {
            _client = client;
        }

        public async Task<ProductVM> GetAllProducts()
        {
            var productDtos = await _client.GetProducts();
        }
    }
}
