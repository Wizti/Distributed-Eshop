using SharedLib;
using StockService.Models.DomainModels;
using StockService.Models.Dtos;

namespace StockService.Services
{
    public interface IStockAppService
    {
        Task<List<StockListDto>> ListAvailableStockAsync();
        Task<StockDto?> FindByArticleNumberAsync(string articleNumber);

        Task IncreaseStockAsync(string articleNumber, int amount);
        Task DecreaseStockAsync(string articleNumber, int amount);
        Task CreateStockAsync(string articleNumber, int initialQuantity);
    }
}
