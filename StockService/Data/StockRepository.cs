using Microsoft.EntityFrameworkCore;
using SharedLib;
using StockService.Models.DomainModels;
using StockService.Models.EntityModels;

namespace StockService.Data
{
    public class StockRepository : IStockRepository
    {
        private readonly StockDbContext _cxt;

        public StockRepository(StockDbContext cxt)
        {
            _cxt = cxt;
        }

        public async Task<List<Stock>> FindFromArticleNumberListAsync(List<ArticleNumber> articleNumbers)
        {
            var articleNumberValues = articleNumbers.Select(an => an.Value).ToList();
            var entities = await _cxt.Stocks.Where(e => articleNumberValues.Contains(e.ArticleNumber)).ToListAsync();
            var domains = entities.Select(e => MapToDomain(e)).ToList();
            return domains;
        }

        public async Task<List<Stock>> ListAvailableStockAsync()
        {
            var entities = await _cxt.Stocks.AsNoTracking().Where(q => q.Quantity > 0).ToListAsync();

            return entities.Select(MapToDomain).ToList();
        }        

        public async Task SaveAsync(Stock stock)
        {
            var entity = MapToEntity(stock);

            var existingEntity = await _cxt.Stocks.FirstOrDefaultAsync(a => a.ArticleNumber == stock.ArticleNumber.Value);

            if (existingEntity == null)
            {
                _cxt.Stocks.Add(entity);
            }
            else
            {
                existingEntity.Quantity = entity.Quantity;
                _cxt.Stocks.Update(existingEntity);                
            }

            await _cxt.SaveChangesAsync();
        }

        public async Task<Stock?> FindByArticleNumberAsync(ArticleNumber articleNumber)
        {
            var stock = await _cxt.Stocks.FirstOrDefaultAsync(s => s.ArticleNumber == articleNumber.Value);
            return stock is null ? null : MapToDomain(stock);
        }

        private static Stock MapToDomain(StockEntity entity)
            => new Stock
            {
                ArticleNumber = ArticleNumber.FromExisting(entity.ArticleNumber),
                Quantity = Quantity.Create(entity.Quantity)
            };

        private static StockEntity MapToEntity(Stock domainStock)
            => new StockEntity
            {
                ArticleNumber = domainStock.ArticleNumber.Value,
                Quantity = domainStock.Quantity.Value
            };

        public async Task SaveDecreasedStockFromList(List<Stock> domains)
        {
            foreach (var domain in domains)
            {
                var entity = await _cxt.Stocks.FirstOrDefaultAsync(e => e.ArticleNumber == domain.ArticleNumber.Value);
                if (entity == null) continue;
                entity.Quantity = domain.Quantity.Value;
                _cxt.Update(entity);
            }
            await _cxt.SaveChangesAsync();
        }
    }
}
