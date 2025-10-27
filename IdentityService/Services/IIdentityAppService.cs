using IdentityService.Models.DTOs;

namespace IdentityService.Services
{
    public interface IIdentityAppService
    {
        Task<string?> LoginAsync(LoginDto dto);
        Task RegisterCustomerAsync(RegisterDto dto);
        Task UpdateAccountAsync(string customerId, UpdateCustomerDto dto);
    }
}
