


using Blazored.LocalStorage;
using System.Net.Http.Headers;
using System.Net.Http.Json;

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

        public async Task<HttpResponseMessage> PostAsync<T>(string uri, T content)
        {
            // await GetBearerToken();
            // adda bearertoken här om de behövs.
            return await _httpClient.PostAsJsonAsync(uri, content);
        }

        public async Task<HttpResponseMessage> PutAsync<T>(string uri, T content)
        {
            // await GetBearerToken();
            // adda bearertoken här om de behövs.
            return await _httpClient.PutAsJsonAsync(uri, content);
        }
    }
}
