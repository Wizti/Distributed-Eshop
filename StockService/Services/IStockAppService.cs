using SharedLib;
using StockService.Models.DomainModels;
using StockService.Models.Dtos;
using StockService.Models.DTOs;

namespace StockService.Services
{
    public interface IStockAppService
    {
        Task<StockListDto> ListAvailableStockAsync();
        Task<StockListDto> FindFromArticleNumberListAsync(ProductListDto dto);
        Task<bool> IncreaseStockAsync(string articleNumber, ChangeStockDto dto);
        Task<bool> DecreaseStockAsync(string articleNumber, ChangeStockDto dto);
        Task DecreaseStockFromOrderAsync(StockListDto dto);
        Task CreateStockAsync(CreateStockDto dto);
    }
}
