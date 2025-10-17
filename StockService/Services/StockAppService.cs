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

        public async Task CreateStockAsync(string articleNumber, int initialQuantity)
        {
            throw new NotImplementedException();
        }

        public async Task DecreaseStockAsync(string articleNumber, int amount)
        {
            throw new NotImplementedException();
        }

        public async Task<StockDto?> FindByArticleNumberAsync(string articleNumber)
        {
            throw new NotImplementedException();
        }

        public async Task IncreaseStockAsync(string articleNumber, int amount)
        {
            throw new NotImplementedException();
        }

        public async Task<StockListDto> ListAvailableStockAsync()
        {
            var availableStocks = await _repository.ListAvailableStockAsync();

            return StockListDto.FromDomain(availableStocks);
        }
    }
}
