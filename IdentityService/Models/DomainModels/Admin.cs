using SharedLib;

namespace IdentityService.Models.DomainModels
{
    public class Admin
    {
        public UserId UserDomainId { get; private set; } = default!;
        public Email Email { get; set; } = default!;
        public FullName FullName { get; set; } = default!;

        private Admin(Email email, FullName fullName)
        {
            Email = email;
            FullName = fullName;
        }
        private Admin(UserId userId, Email email, FullName fullName) : this(email, fullName)
        {
            UserDomainId = userId;
        }

        public static Admin CreateNew(Email email, FullName fullName)
        {
            return new Admin(email, fullName);
        }
        public static Admin FromExisting(UserId userId, Email email, FullName fullName)
        {
            return new Admin(userId, email, fullName);
        }
    }
}
