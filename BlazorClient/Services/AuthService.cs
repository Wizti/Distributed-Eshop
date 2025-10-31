using BlazorClient.Models.DTOs;
using BlazorClient.Models.VMs;
using BlazorClient.Providers;
using BlazorClient.Services.Base;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Json;
using System.Reflection.Metadata.Ecma335;

namespace BlazorClient.Services
{
    public class AuthService : IAuthService
    {
        private readonly IClient _client;
        private readonly ILocalStorageService _localStorageService;
        private readonly ApiAuthStateProvider _apiAuthStateProvider;

        public AuthService(IClient client, ILocalStorageService localStorageService, ApiAuthStateProvider apiauthStateProvider)
        {
            _client = client;
            _localStorageService = localStorageService;
            _apiAuthStateProvider = apiauthStateProvider;
        }

        public async Task<bool> Login(LoginVM loginVM)
        {
            try
            {
                LoginDto dto = new LoginDto
                {
                    Email = loginVM.Email,
                    Password = loginVM.Password
                };

                var response = await _client.PostAsync("api/auth/login", dto);

                if (!response.IsSuccessStatusCode)
                {
                    return false;
                }

                var content = await response.Content.ReadAsStringAsync();
                await _localStorageService.SetItemAsync("authToken", content);

                await _apiAuthStateProvider.LoggedIn();

                var userId = await _apiAuthStateProvider.GetUserIdFromJwt();
                await _localStorageService.SetItemAsync("userId", userId);

                return true;
            }
            catch (Exception e)
            {
                throw new Exception("An error occurred during login.", e);
            }            
        }

        public async Task Logout()
        {
            await _apiAuthStateProvider.LoggedOut();
        }

        public async Task<bool> Register(RegisterVM registerVM)
        {
            var dto = new RegisterDto
            {
                Email = registerVM.Email,
                FirstName = registerVM.FirstName,
                LastName = registerVM.LastName,
                Password = registerVM.Password,
                Street = registerVM.Street,
                PostalCode = registerVM.PostalCode,
                City = registerVM.City,
                PhoneNumber = registerVM.PhoneNumber
            };

            try
            {
                var response = await _client.PostAsync("api/auth/register", dto);
                if (!response.IsSuccessStatusCode) return false;

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred when registering.", ex);
            }
        }

        //public async Task<CustomerVM> GetCustomerById(string userId)
        //{

        //}

        public async Task<string> GetUserIdFromLocalStorage()
        {

            var userId = await _localStorageService.GetItemAsync<string>("userId");
            if (userId == null)
                throw new Exception("UserId could not be found.");
            return userId;
        }
    }
}
