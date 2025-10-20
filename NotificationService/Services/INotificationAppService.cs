using SharedLib;

namespace NotificationService.Services
{
    public interface INotificationAppService
    {
        Task SendNotificationAsync(NotificationDto dto);
    }
}
