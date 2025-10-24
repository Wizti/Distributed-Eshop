using IdentityService.Models.DomainModels;
using SharedLib;

namespace IdentityService.Data
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByEmailAsync(Email email);
        Task<Customer?> GetByUserIdAsync(UserId userId);
    }
}
