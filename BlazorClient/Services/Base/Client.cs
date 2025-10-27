


using Blazored.LocalStorage;
using System.Net.Http.Headers;

namespace BlazorClient.Services.Base
{
    public class Client : IClient
    {
        private readonly ILocalStorageService _localStorageService;
        public HttpClient _httpClient { get; }

        public Client(ILocalStorageService localStorageService, HttpClient httpClient)
        {
            _localStorageService = localStorageService;
            _httpClient = httpClient;
        }

        public async Task GetProducts(string uri)
        {
            var products =  await _httpClient.GetAsync(uri);
        }
        
    }
}
