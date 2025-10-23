using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SharedLib
{
    public record UserId
    {

        public string Value { get; init; }

        private UserId(string value)
        {
            Value = value;
        }
        public static UserId CreateNew()
        {
            return new UserId(GenerateId());
        }

        public static UserId FromExisting(string existingId)
        {
            var pattern = @"^[A-Z0-9]{4}-[A-Z0-9]{4}$";
            bool isValid = Regex.IsMatch(existingId.ToUpper(), pattern);

            var isGuid = Guid.TryParse(existingId, out var guid);
            if (!isValid) throw new ArgumentException();

            return new UserId(existingId);
        }

        private UserId() : this(string.Empty) { }

        private static string GenerateId()
        {
            var random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var body = new string(Enumerable.Range(0, 8)
                .Select(_ => chars[random.Next(chars.Length)]).ToArray());
            var partOne = body[..4];
            var partTwo = body[4..];

            return $"{partOne}-{partTwo}";
        }
    }
}
