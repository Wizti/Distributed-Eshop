using BlazorClient.Models.VMs;

namespace BlazorClient.Services
{
    public interface IAuthService
    {
        Task<bool> Login(LoginVM loginVM);
        Task Logout();
        Task<bool> Register(RegisterVM registerVM);
        Task<string> GetUserIdFromLocalStorage();
    }
}
