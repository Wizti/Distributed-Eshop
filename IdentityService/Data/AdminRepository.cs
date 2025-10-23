using IdentityService.Models.DomainModels;
using SharedLib;

namespace IdentityService.Data
{
    public class AdminRepository : IAdminRepository
    {
        public Task<Admin?> FindByAdminIdAsync(UserId_ adminId)
        {
            throw new NotImplementedException();
        }

        public Task<Admin?> FindByEmailAsync(string email)
        {
            throw new NotImplementedException();
        }

        public Task SaveAsync(Admin admin, string password)
        {
            throw new NotImplementedException();
        }
    }
}
