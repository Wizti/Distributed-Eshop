
using NotificationService.Models.DTOs;

namespace NotificationService.Services.HttpClients
{
    public class NotificationApiClient : INotificationApiClient
    {
        private readonly HttpClient _client;

        public NotificationApiClient(HttpClient client)
        {
            _client = client;
        }

        public async Task<bool> CheckEmailAvailability(CheckEmailDto dto)
        {
            var response = await _client.PostAsJsonAsync("api/auth/emailAvailable", dto);
            return response.IsSuccessStatusCode;
        }
    }
}
