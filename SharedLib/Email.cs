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
            try
            {
                _ = new MailAddress(value);
                return new Email(value);
            }
            catch
            {
                throw new ArgumentException("Input is not a valid email address.");
            }
        }
    }
}
