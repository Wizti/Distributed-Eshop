using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLib
{
    public record Credentials
    {
        public Email Email { get; }
        public string Password { get; } = string.Empty;

        private Credentials(string email, string password)
        {
            Email = Email.Create(email);
            Password = password;
        }

        public static Credentials Create(string email, string password)
        {
            return new Credentials(email, password);
        }
    }
}
