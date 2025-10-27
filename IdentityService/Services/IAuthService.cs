using IdentityService.Models.DomainModels;
using SharedLib;

namespace IdentityService.Services
{
    public interface IAuthService
    {
        Task RegisterAsync(Customer customer, Credentials credentials);
        Task<string?> CheckCredentialsAsync(Credentials credentials);
        Task UpdateCustomerAsync(Customer customer);
        Task<Customer?> FindCustomerByEmailAsync(Email email);
    }
}
