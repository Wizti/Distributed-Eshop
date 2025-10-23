using IdentityService.Data;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Services
{
    public class IdentityAppService : IIdentityAppService
    {
        private readonly IAuthService _authService;
        private readonly ICustomerRepository _customerRepository;

        public IdentityAppService(IAuthService authService, ICustomerRepository customerRepository)
        {
            _authService = authService;
            _customerRepository = customerRepository;
        }
    }
}
