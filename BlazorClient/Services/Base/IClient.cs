
namespace BlazorClient.Services.Base
{
    public interface IClient
    {
        Task<HttpResponseMessage> GetAsync(string uri);
        Task<HttpResponseMessage> PostAsync<T>(string uri, T content);
        Task<HttpResponseMessage> PutAsync<T>(string uri, T content);
    }
}
