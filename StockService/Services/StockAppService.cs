using StockService.Services.HttpClients;

namespace StockService.Services
{
    public class StockAppService : IStockAppService
    {
        private readonly StockApiClient _client;

        public StockAppService(StockApiClient client)
        {
            _client = client;
        }
    }
}
