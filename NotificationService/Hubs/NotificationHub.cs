using Microsoft.AspNetCore.SignalR;
using NotificationService.Exceptions;
using NotificationService.Models.DTOs;
using NotificationService.Services;

namespace NotificationService.Hubs
{
    public class NotificationHub : Hub, INotificationHub
    {
        private readonly INotificationAppService _notificationAppService;

        public NotificationHub(INotificationAppService notificationAppService)
        {
            _notificationAppService = notificationAppService;
        }

        public async Task CheckEmailAvailability(CheckEmailDto dto)
        {
            var emailAvailabilityDto = new EmailAvailabilityDto
            {
                ConnectionId = Context.ConnectionId,
                Email = dto.Email
            };

            try
            {
                await _notificationAppService.IsEmailAvailableAsync(emailAvailabilityDto);
            }
            catch (MissingIdentifierException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error has occurred: {ex.Message}.");
            }
        }
    }
}
