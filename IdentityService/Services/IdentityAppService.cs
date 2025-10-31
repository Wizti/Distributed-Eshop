using IdentityService.Data;
using IdentityService.Data.Mappings;
using IdentityService.Exceptions;
using IdentityService.Models.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SharedLib;

namespace IdentityService.Services
{
    public class IdentityAppService : IIdentityAppService
    {
        private readonly IAuthService _authService;
        private readonly ICustomerRepository _customerRepository;
        private readonly ILogger<IdentityAppService> _logger;

        public IdentityAppService(IAuthService authService, ICustomerRepository customerRepository, ILogger<IdentityAppService> logger)
        {
            _authService = authService;
            _customerRepository = customerRepository;
            _logger = logger;
        }

        public async Task<CustomerDto> GetCustomerById(string customerId)
        {
            var userId = UserId.FromExisting(customerId);
            var customer = await _customerRepository.GetByCustomerIdAsync(userId);
            if (customer == null)
                throw new NotFoundException($"Customer with ID: {customerId} not found.");
            return customer.ToDto();
        }

        public async Task<string?> LoginAsync(LoginDto dto)
        {
            var credentials = Credentials.Create(dto.Email, dto.Password);
            var token = await _authService.CheckCredentialsAsync(credentials);
            return token;
        }

        public async Task RegisterCustomerAsync(RegisterDto dto)
        {
            var credentials = Credentials.Create(dto.Email, dto.Password);
            int maxRetries = 3;
            for (int i = 0; i < maxRetries; i++)
            {
                var customer = dto.ToDomain();
                try
                {
                    _logger.LogInformation("Attempting to register customer in database... Attempt {AttemptNumber} for Customer {UserDomainId}", i + 1, customer.UserDomainId.Value);
                    await _authService.RegisterAsync(customer, credentials);
                }
                catch (DbUpdateException)
                {
                    if (i == maxRetries - 1)
                    {
                        _logger.LogError("Failed to register customer after several retries. Aborting...");
                        throw;
                    }
                    _logger.LogWarning("Duplicate UserDomainId detected. Retrying...");
                    continue;
                }
                break;
            }
        }

        public async Task UpdateAccountAsync(string customerId, UpdateCustomerDto dto)
        {
            var customer = await _customerRepository.GetByCustomerIdAsync(UserId.FromExisting(customerId));
            if (customer == null)
                throw new NotFoundException($"Customer with ID: {customerId} could not be found.");
            dto.MapOnto(customer);
            Console.WriteLine(customer.Address.City);

            await _authService.UpdateCustomerAsync(customer);
        }
    }
}
