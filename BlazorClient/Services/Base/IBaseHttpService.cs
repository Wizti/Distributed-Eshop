namespace BlazorClient.Services.Base
{
    public interface IBaseHttpService
    {
        Task<T?> GetAsync<T>(string uri);
        Task PostAsync<T>(string uri, T data);
    }
}
