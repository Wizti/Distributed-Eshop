namespace ProductService.Services.HttpClients
{
    public class ProductApiClient
    {
        private readonly HttpClient _httpClient;

        public ProductApiClient(HttpClient httpClient )
        {
            _httpClient = httpClient;
        }
    }
}
