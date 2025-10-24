using SharedLib;

namespace IdentityService.Models.EntityModels
{
    public class CustomerEntity : User
    {
        public string Street { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public CustomerEntity()
        {
            Role = AppRoles.Customer;
        }
    }
}
