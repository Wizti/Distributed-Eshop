using IdentityService.Models.DomainModels;
using SharedLib;

namespace IdentityService.Services
{
    public interface IAuthService
    {
        Task<string?> CheckCredentialsAsync(Credentials credentials);
    }
}
