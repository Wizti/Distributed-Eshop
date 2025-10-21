using NotificationService.Models.DTOs;

namespace NotificationService.Hubs
{
    public interface INotificationHub
    {
        Task CheckEmailAvailability(CheckEmailDto dto);
    }
}
