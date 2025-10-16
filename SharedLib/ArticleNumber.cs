using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SharedLib
{
    public record ArticleNumber
    {
        public string Value { get; init; }

        private ArticleNumber(string value)
        {
            Value = value;
        }

        public static ArticleNumber CreateNew(string prefix)
        {
           if (string.IsNullOrWhiteSpace(prefix) || prefix.Length != 3)
                throw new ArgumentException("Prefix cannot be null and must be exactly 3 characters", nameof(prefix));
            // Lägg till return ?

            var time = DateTime.Now.ToString("HHmmssfff");
            var number = Guid.NewGuid().ToString("N")[..6].ToUpper();
            string value = $"{prefix}-{time}-{number}";

            return new ArticleNumber(value);
        }

        public static ArticleNumber FromExisting(string existingValue)
        {
            var pattern = @"^[A-Z]{3}-\d{9}-[A-Z0-9]{6}$";
            bool isValid = Regex.IsMatch(existingValue, pattern);

            if (!isValid)
            {
                throw new ArgumentException("Value is not a valid ArticleNumber", nameof(existingValue));
            }

            return new ArticleNumber(existingValue);
        }

        private ArticleNumber() : this(string.Empty) { }
    }
}
