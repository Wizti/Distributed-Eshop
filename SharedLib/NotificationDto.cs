using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLib
{
    public class NotificationDto
    {
        public string? Message { get; set; }
        public string? UserId { get; set; }
        public string? ConnectionId { get; set; }
        public object? Data { get; set; }
    }
}
