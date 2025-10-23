using SharedLib;

namespace IdentityService.Models.EntityModels
{
    public class AdminEntity : User
    {
        public AdminEntity()
        {
            Role = Roles.Admin;
        }
    }
}
