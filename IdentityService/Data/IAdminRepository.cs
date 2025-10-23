using IdentityService.Models.DomainModels;
using SharedLib;

namespace IdentityService.Data
{
    public interface IAdminRepository
    {
        Task SaveAsync(Admin admin, string password);
        Task<Admin?> FindByEmailAsync(string email);
        Task<Admin?> FindByAdminIdAsync(UserId_ adminId);
    }
}
