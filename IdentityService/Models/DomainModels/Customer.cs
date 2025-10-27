using SharedLib;

namespace IdentityService.Models.DomainModels
{
    public class Customer
    {
        public UserId UserDomainId { get; private set; } = default!;
        public Email Email { get; private set; } = default!;
        public Address Address { get; private set; } = default!;
        public FullName FullName { get; private set; } = default!;
        public PhoneNumber PhoneNumber { get; private set; } = default!;

        private Customer(Email email, Address address, FullName fullName, PhoneNumber phoneNumber)
        {
            Email = email;
            Address = address;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
        private Customer(UserId userId, Email email, Address address, FullName fullName, PhoneNumber phoneNumber) : this(email, address, fullName, phoneNumber)
        {
            UserDomainId = userId;
        }

        public static Customer CreateNew(Email email, Address address, FullName fullName, PhoneNumber phoneNumber) 
        {
            return new Customer(UserId.CreateNew(), email, address, fullName, phoneNumber);
        }
        public static Customer FromExisting(UserId userId, Email email, Address address, FullName fullName, PhoneNumber phoneNumber)
        {
            return new Customer(userId, email, address, fullName, phoneNumber);
        }

        public void ChangeFullName(FullName fullName) => FullName = fullName;
        public void ChangeAddress(Address address) => Address = address;
        public void ChangePhoneNumber(PhoneNumber phoneNumber) => PhoneNumber = phoneNumber;
    }
}
