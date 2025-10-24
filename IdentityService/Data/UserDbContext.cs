using IdentityService.Models.EntityModels;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SharedLib;

namespace IdentityService.Data
{
    public class UserDbContext : IdentityDbContext<User>
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<User>()
                .ToTable("AspNetUsers")
                .HasDiscriminator<string>("Role")
                .HasValue<User>("User")
                .HasValue<AdminEntity>(AppRoles.Admin)
                .HasValue<CustomerEntity>(AppRoles.Customer);


            builder.Entity<User>(e =>
            {
                e.HasIndex(u => u.UserDomainId).IsUnique();
            });
        }
        public DbSet<User> Users { get; set; }
    }
}
