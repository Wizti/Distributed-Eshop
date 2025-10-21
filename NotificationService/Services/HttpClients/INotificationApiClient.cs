using NotificationService.Models.DTOs;

namespace NotificationService.Services.HttpClients
{
    public interface INotificationApiClient
    {
        Task<bool> CheckEmailAvailability(CheckEmailDto dto);
    }
}
