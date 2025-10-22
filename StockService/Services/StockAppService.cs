using SharedLib;
using StockService.Data;
using StockService.Models.DomainModels;
using StockService.Models.Dtos;
using StockService.Models.DTOs;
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

        public async Task CreateStockAsync(CreateStockDto dto)
        {
            var stock = dto.ToDomain();

            await _repository.SaveAsync(stock);
        }

        public async Task<bool> DecreaseStockAsync(string articleNumber, ChangeStockDto dto)
        {
            var validArticleNumber = ArticleNumber.FromExisting(articleNumber);

            var stock = await _repository.FindByArticleNumberAsync(validArticleNumber);

            if (stock == null) return false;

            var amount = dto.ToDomain();
            var newStock = stock.Decrease(amount);

            await _repository.SaveAsync(newStock);

            return true;
        }

        public async Task DecreaseStockFromOrderAsync(StockListDto dto)
        {
            var articleNumbers = dto.Stocks.Select(s => ArticleNumber.FromExisting(s.ArtNumber)).ToList();
            var stocksDelta = dto.ToDomain();
            var totalStocks = await _repository.FindFromArticleNumberListAsync(articleNumbers);
            var newTotalStocks = new List<Stock>();

            foreach (var s in totalStocks)
            {
                var stockDelta = stocksDelta.FirstOrDefault(d => d.ArticleNumber == s.ArticleNumber);
                if (stockDelta == null) continue;
                 newTotalStocks.Add(s.Decrease(stockDelta.Quantity));
            }

            await _repository.SaveDecreasedStockFromList(newTotalStocks);
        }

        public async Task<StockListDto> FindFromArticleNumberListAsync(ProductListDto dto)
        {
            var articleNumberList = dto.ArticleNumbers.Select(an => ArticleNumber.FromExisting(an)).ToList();
            var stocks = await _repository.FindFromArticleNumberListAsync(articleNumberList);

            var stockListDto = StockListDto.FromDomain(stocks);
            return stockListDto;
        }

        public async Task<bool> IncreaseStockAsync(string articleNumber, ChangeStockDto dto)
        {
            var validArticleNumber = ArticleNumber.FromExisting(articleNumber);

            var stock = await _repository.FindByArticleNumberAsync(validArticleNumber);

            if (stock == null) return false;

            var amount = dto.ToDomain();
            var newStock = stock.Increase(amount);

            await _repository.SaveAsync(newStock);

            return true;
        }

        public async Task<StockListDto> ListAvailableStockAsync()
        {
            var availableStocks = await _repository.ListAvailableStockAsync();

            return StockListDto.FromDomain(availableStocks);
        }
    }
}
