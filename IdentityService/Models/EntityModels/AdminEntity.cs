using SharedLib;

namespace IdentityService.Models.EntityModels
{
    public class AdminEntity : User
    {
        public AdminEntity()
        {
            Role = AppRoles.Admin;
        }
    }
}
