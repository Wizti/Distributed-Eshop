
namespace BlazorClient.Services.Base
{
    public interface IClient
    {
        Task<HttpResponseMessage> GetAsync(string uri);
    }
}
