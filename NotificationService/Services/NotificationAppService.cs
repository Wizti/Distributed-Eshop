using Microsoft.AspNetCore.SignalR;
using NotificationService.Exceptions;
using NotificationService.Hubs;
using NotificationService.Models.DTOs;
using NotificationService.Services.HttpClients;
using SharedLib;

namespace NotificationService.Services
{
    public class NotificationAppService : INotificationAppService
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly INotificationApiClient _client;

        public NotificationAppService(IHubContext<NotificationHub> hubContext, INotificationApiClient client)
        {
            _hubContext = hubContext;
            _client = client;
        }

        public async Task IsEmailAvailableAsync(EmailAvailabilityDto dto)
        {
            var checkEmailDto = new CheckEmailDto { Email = dto.Email };
            var isAvailable = await _client.CheckEmailAvailability(checkEmailDto);

            var notificationDto = new NotificationDto
            {
                ConnectionId = dto.ConnectionId,
                Data = isAvailable
            };

            await SendNotificationAsync(notificationDto);
        }

        public async Task SendNotificationAsync(NotificationDto dto)
        {
            IClientProxy user;

            if (!string.IsNullOrEmpty(dto.UserId))
            {
                user = _hubContext.Clients.User(dto.UserId);
            }
            else if (!string.IsNullOrEmpty(dto.ConnectionId))
            {
                user = _hubContext.Clients.User(dto.ConnectionId);
            }
            else
            {
                throw new MissingIdentifierException("No valid UserId or ConnectionId was submitted.");
            }

            var payload = dto.Data ?? new { Message = dto.Message };
            Console.WriteLine($"Sending notification: {payload}");
            await user.SendAsync("ReceiveNotification", payload);
        }
    }
}
