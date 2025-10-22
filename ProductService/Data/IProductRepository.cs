using ProductService.Models.DomainModels;
using ProductService.Models.EntityModels;
using SharedLib;

namespace ProductService.Data
{
    public interface IProductRepository
    {
        Task<Product?> GetByArticleNumberAsync(ArticleNumber articleNumber);
        Task<List<Product>> GetAllProductsAsync();
        Task SaveAsync(Product product);
        Task RemoveProductByArticleNumber(Product product);

        Task<List<Product>> GetProductsFromList(List<ArticleNumber> articleNumbers);
    }
}
