using IdentityService.Data.Mappings;
using IdentityService.Models.DomainModels;
using IdentityService.Models.EntityModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SharedLib;

namespace IdentityService.Data
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly UserDbContext _ctx;

        public CustomerRepository(UserDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<Customer?> GetByCustomerIdAsync(UserId userId)
        {
            var entity = await _ctx.Users.FirstOrDefaultAsync(c => c.UserDomainId == userId.Value) as CustomerEntity;
            return entity is null ? null : entity.ToDomain();
        }


    }
}
