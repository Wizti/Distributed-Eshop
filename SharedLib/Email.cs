using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace SharedLib
{
    public record Email
    {
        public string Value { get; }
        private Email(string value)
        {
            Value = value;
        }

        public static Email Create(string value)
        {
            var email = new MailAddress(value);
            if (!(email.Address == value))
                throw new ArgumentException("Input is not a valid email address.");
            return new Email(value);
        }
    }
}
