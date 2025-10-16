using ProductService.Services.HttpClients;

namespace ProductService.Services
{
    public class ProductAppService : IProductAppService
    {
        private readonly ProductApiClient _client;

        public ProductAppService(ProductApiClient client)
        {
            _client = client;
        }
    }
}
