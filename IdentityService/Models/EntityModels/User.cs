using Microsoft.AspNetCore.Identity;

namespace IdentityService.Models.EntityModels
{
    public abstract class User : IdentityUser
    {
        public string DomainId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
