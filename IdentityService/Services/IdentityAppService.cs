using IdentityService.Data;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Services
{
    public class IdentityAppService : IIdentityAppService
    {
        private readonly IAuthService _authService;

        public IdentityAppService(IAuthService authService)
        {
            _authService = authService;
        }

        public Task Login()
        {
            throw new NotImplementedException();
        }

        public Task RegisterCustomer()
        {
            throw new NotImplementedException();
        }

        public Task UpdateAccount()
        {
            throw new NotImplementedException();
        }
    }
}
