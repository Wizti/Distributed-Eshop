namespace IdentityService.Services
{
    public interface IIdentityAppService
    {
        Task Login();
        Task RegisterCustomer();
        Task UpdateAccount();
    }
}
