using IdentityService.Models.DomainModels;

namespace IdentityService.Services
{
    public interface IAuthService
    {
        Task<string> GenerateJwtTokenAsync(Customer customer);
        Task<bool> CheckPasswordAsync(Customer customer, string password);
    }
}
