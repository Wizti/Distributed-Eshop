using StockService.Data;
using StockService.Models.Dtos;
using StockService.Services.HttpClients;

namespace StockService.Services
{
    public class StockAppService : IStockAppService
    {
        private readonly IStockApiClient _client;
        private readonly IStockRepository _repository;

        public StockAppService(IStockApiClient client, IStockRepository repository)
        {
            _client = client;
            _repository = repository;
        }

        public Task CreateStockAsync(string articleNumber, int initialQuantity)
        {
            throw new NotImplementedException();
        }

        public Task DecreaseStockAsync(string articleNumber, int amount)
        {
            throw new NotImplementedException();
        }

        public Task<StockDto?> FindByArticleNumberAsync(string articleNumber)
        {
            throw new NotImplementedException();
        }

        public Task IncreaseStockAsync(string articleNumber, int amount)
        {
            throw new NotImplementedException();
        }

        public Task<List<StockListDto>> ListAvailableStockAsync()
        {
            throw new NotImplementedException();
        }
    }
}
