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

        public static ArticleNumber Create(string prefix)
        {
            if (string.IsNullOrWhiteSpace(prefix) || prefix.Length != 3)
                throw new ArgumentException("Prefix cannot be null and must be exactly 3 characters", nameof(prefix));
            // Lägg till return ?

            var rnd = new Random();
            var time = DateTime.Now.ToString("HHmmssfff");
            var number = Guid.NewGuid().ToString("N")[..6].ToUpper();
            string value = $"{prefix}-{time}-{number}";

            return new ArticleNumber(value);
        }

        public static ArticleNumber From(string value)
        {
            var pattern = @"^[A-Z]{3}-\d{9}-[A-Z0-9]{6}$";
            bool isValid = Regex.IsMatch(value, pattern);

            if (!isValid)
            {
                throw new ArgumentException("Value is not a valid ArticleNumber", nameof(value));
            }

            return new ArticleNumber(value);
        }

        private ArticleNumber() : this(string.Empty) { }
    }
}
