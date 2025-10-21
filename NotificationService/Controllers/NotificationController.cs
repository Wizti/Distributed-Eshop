using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NotificationService.Exceptions;
using NotificationService.Services;
using SharedLib;

namespace NotificationService.Controllers
{
    [Route("api/notifications")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationAppService _notificationService;

        public NotificationController(INotificationAppService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpPost]
        public async Task<IActionResult> SendNotification([FromBody] NotificationDto dto)
        {
            try
            {
                await _notificationService.SendNotificationAsync(dto);
                return NoContent();
            }
            catch (MissingIdentifierException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An unexpected error has occurred: {ex.Message}.");
            }
        }
    }
}
