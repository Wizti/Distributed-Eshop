
namespace BlazorClient.Services.Base
{
    public interface IClient
    {
        Task<HttpResponseMessage> GetProducts(string uri);
    }
}
