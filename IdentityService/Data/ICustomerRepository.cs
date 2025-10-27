using IdentityService.Models.DomainModels;
using SharedLib;

namespace IdentityService.Data
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByCustomerIdAsync(UserId userId);
    }
}
