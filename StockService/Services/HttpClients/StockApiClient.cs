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


        /*public async Task<decimal> GetStockPriceAsync(string symbol)
        {
            var response = await _httpClient.GetAsync($"/api/stocks/{symbol}/price");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return decimal.Parse(content);
        }*/
    }
}
