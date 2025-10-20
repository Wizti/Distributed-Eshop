using SharedLib;
using StockService.Models.DomainModels;
using StockService.Models.Dtos;

namespace StockService.Services
{
    public interface IStockAppService
    {
        Task<StockListDto> ListAvailableStockAsync();
        Task<StockDto?> FindByArticleNumberAsync(string articleNumber);

        Task<bool> IncreaseStockAsync(string articleNumber, ChangeStockDto dto);
        Task<bool> DecreaseStockAsync(string articleNumber, ChangeStockDto dto);
        Task CreateStockAsync(CreateStockDto dto);
    }
}
