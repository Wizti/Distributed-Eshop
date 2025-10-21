using NotificationService.Models.DTOs;
using SharedLib;

namespace NotificationService.Services
{
    public interface INotificationAppService
    {
        Task SendNotificationAsync(NotificationDto dto);
        Task IsEmailAvailableAsync(EmailAvailabilityDto dto);
    }
}
