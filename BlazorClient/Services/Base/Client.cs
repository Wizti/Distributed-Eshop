


using Blazored.LocalStorage;
using System.Net.Http.Headers;

namespace BlazorClient.Services.Base
{
    public class Client : IClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorageService;

        public Client(HttpClient httpClient, ILocalStorageService localStorage)
        {
            _httpClient = httpClient;
            _localStorageService = localStorage;
        }

        protected async Task GetBearerToken()
        {
            var token = await _localStorageService.GetItemAsync<string>("authToken");

            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<HttpResponseMessage> GetAsync(string uri)
        {
            // await GetBearerToken();
            // adda bearertoken här om de behövs.
            return await _httpClient.GetAsync(uri);
        }
    }
}
