namespace StockService.Services.HttpClients
{
    public class StockApiClient : IStockApiClient
    {
        private readonly HttpClient _httpClient;

        public StockApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Lägg till HTTP -anrop till externa API:er här

    }
}
