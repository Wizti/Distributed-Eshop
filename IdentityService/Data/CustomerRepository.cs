using IdentityService.Models.DomainModels;
using IdentityService.Models.EntityModels;
using Microsoft.AspNetCore.Identity;
using SharedLib;

namespace IdentityService.Data
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly UserManager<User> _userManager;

        public CustomerRepository(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public Task<Customer?> FindByCustomerIdAsync(CustomerId customerId)
        {
            throw new NotImplementedException();
        }

        public Task<Customer?> FindByEmailAsync(string email)
        {
            throw new NotImplementedException();
        }

        public Task SaveAsync(Customer customer, string password)
        {
            throw new NotImplementedException();
        }
    }
}
