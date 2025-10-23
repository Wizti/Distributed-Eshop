using IdentityService.Models.DomainModels;
using SharedLib;

namespace IdentityService.Data
{
    public interface ICustomerRepository
    {
        Task SaveAsync(Customer customer, string password);
        Task<Customer?> FindByEmailAsync(string email);
        Task<Customer?> FindByCustomerIdAsync(CustomerId customerId);
    }
}
