


using Blazored.LocalStorage;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BlazorClient.Services.Base
{
    public class Client : IClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorageService;
        private readonly SessionTracker _sessionTracker;

        public Client(HttpClient httpClient, ILocalStorageService localStorage, SessionTracker sessionTracker)
        {
            _httpClient = httpClient;
            _localStorageService = localStorage;
            _sessionTracker = sessionTracker;
        }

        protected async Task GetBearerToken()
        {
            var token = await _localStorageService.GetItemAsync<string>("authToken");
            var sessionId = _sessionTracker.GetSessionId() ?? "NoSession";
            var userId = await _localStorageService.GetItemAsStringAsync("userId") ?? "Anonymous";

            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            _httpClient.DefaultRequestHeaders.Remove("X-Session-ID");
            _httpClient.DefaultRequestHeaders.Add("X-Session-ID", sessionId);
            _httpClient.DefaultRequestHeaders.Remove("X-User-ID");
            _httpClient.DefaultRequestHeaders.Add("X-User-ID", userId);
        }

        public async Task<HttpResponseMessage> GetAsync(string uri)
        {
            await GetBearerToken();
            // adda bearertoken här om de behövs.
            return await _httpClient.GetAsync(uri);
        }

        public async Task<HttpResponseMessage> PostAsync<T>(string uri, T content)
        {
            await GetBearerToken();
            // adda bearertoken här om de behövs.
            return await _httpClient.PostAsJsonAsync(uri, content);
        }

        public async Task<HttpResponseMessage> PutAsync<T>(string uri, T content)
        {
            await GetBearerToken();
            // adda bearertoken här om de behövs.
            return await _httpClient.PutAsJsonAsync(uri, content);
        }
    }
}
