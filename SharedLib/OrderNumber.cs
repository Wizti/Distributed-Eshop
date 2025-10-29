using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SharedLib
{
    public record OrderNumber
    {
        public string Value { get; set; }

        private OrderNumber(string value)
        {
            Value = value;
        }

        public static OrderNumber CreateNew()
        {
            var prefix = "ORD";
            string value = $"{prefix}-{GenerateId()}";

            return new OrderNumber(value);
        }

        public static OrderNumber FromExisting(string existingValue)
        {

            var pattern = @"^ORD-[A-Za-z0-9]{3}-[A-Za-z0-9]{5}$";
            bool isValid = Regex.IsMatch(existingValue, pattern);

            if (!isValid) throw new ArgumentException("Could not create order number from existing.");

            return new OrderNumber(existingValue);
        }

        private static string GenerateId()
        {
            var random = new Random();
            var upperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var lowerChars = upperChars.ToLower();
            var numbers = "0123456789";
            var chars = upperChars + lowerChars + numbers;

            var body = new string(Enumerable.Range(0, 8)
                .Select(_ => chars[random.Next(chars.Length)]).ToArray());
            var partOne = body[..3];
            var partTwo = body[3..];

            return $"{partOne}-{partTwo}";
        }
    }
}
