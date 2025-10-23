using IdentityService.Models.DomainModels;
using IdentityService.Models.EntityModels;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;

        public AuthService(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public Task<bool> CheckPasswordAsync(Customer customer, string password)
        {
            throw new NotImplementedException();
        }

        public Task<string> GenerateJwtTokenAsync(Customer customer)
        {
            throw new NotImplementedException();
        }
    }
}
