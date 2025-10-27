using IdentityService.Data.Mappings;
using IdentityService.Exceptions;
using IdentityService.Models.DomainModels;
using IdentityService.Models.EntityModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using SharedLib;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace IdentityService.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration _configuration;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AuthService(UserManager<User> userManager, IConfiguration configuration, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _configuration = configuration;
            _roleManager = roleManager;
        }

        public async Task<string?> CheckCredentialsAsync(Credentials credentials)
        {
            var user = await _userManager.FindByEmailAsync(credentials.Email.Value);
            if (user == null) return null;

            var passwordMatch = await _userManager.CheckPasswordAsync(user, credentials.Password);
            if (!passwordMatch) return null;

            var jwt = await GenerateJwtAsync(user);
            return jwt;
        }

        public async Task<Customer?> FindCustomerByEmailAsync(Email email)
        {
            var customerEntity = await _userManager.FindByEmailAsync(email.Value) as CustomerEntity;
            return customerEntity is null ? null : customerEntity.ToDomain();
        }

        public async Task RegisterAsync(Customer customer, Credentials credentials)
        {
            var customerEntity = customer.ToEntity();
            customerEntity.UserName = customerEntity.Email;
            var response = await _userManager.CreateAsync(customerEntity, credentials.Password);
            if (!response.Succeeded)
                throw new ArgumentException(string.Join("; ", response.Errors.Select(e => e.Description)));
            await _userManager.AddToRoleAsync(customerEntity, AppRoles.Customer);
        }

        public async Task UpdateCustomerAsync(Customer customer)
        {
            var customerEntity = await _userManager.FindByEmailAsync(customer.Email.Value) as CustomerEntity;
            if (customerEntity == null)
                throw new NotFoundException("No user found.");
            customer.MapOnto(customerEntity);
            await _userManager.UpdateAsync(customerEntity);
        }

        private async Task<string> GenerateJwtAsync(User user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var claimRoles = roles.Select(role => new Claim("roles", role)).ToList();
            foreach (var role in claimRoles)
            {
                Console.WriteLine(role.Value);
            }
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserDomainId),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            }
            .Union(claimRoles);

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JwtSettings:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(Convert.ToInt32(_configuration["JwtSettings:DurationInMinutes"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
