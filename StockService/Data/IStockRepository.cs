using SharedLib;
using StockService.Models.DomainModels;

namespace StockService.Data
{
    public interface IStockRepository
    {
        Task<List<Stock>> FindFromArticleNumberListAsync(List<ArticleNumber> articleNumbers);
        Task<Stock?> FindByArticleNumberAsync(ArticleNumber articleNumber);
        Task<List<Stock>> ListAvailableStockAsync();
        Task SaveDecreasedStockFromList(List<Stock> stocks);
        Task SaveAsync(Stock stock);
    }
}
