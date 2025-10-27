using Blazored.LocalStorage;
using System.Net.Http;
using System.Net.Http.Headers;

namespace BlazorClient.Services.Base
{
    public class BaseHttpService
    {
        private readonly IClient _client;
        private readonly ILocalStorageService _localStorageService;

        public BaseHttpService(IClient client, ILocalStorageService localStorageService)
        {
            _client = client;
            _localStorageService = localStorageService;
        }

        /*public async Task<T?> GetAsync<T>(string uri)
        {
            var response = await _client.GetProducts(uri);

            if(response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<T>();
                return data;
            }
        }*/
        protected async Task GetBearerToken()
        {
            var token = await _localStorageService.GetItemAsync<string>("authToken");

            if (!string.IsNullOrEmpty(token))
            {
                _client. DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public Task PostAsync<T>(string uri, T data)
        {
            throw new NotImplementedException();
        }
    }
}
