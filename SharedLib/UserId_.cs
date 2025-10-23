using System.Text.RegularExpressions;

namespace SharedLib
{
    public record UserId_
    {
        public string Value { get; init; }

        private UserId_(string value)
        {
            Value = value;
        }
        public static UserId_ CreateNew()
        {
            return new UserId_(GenerateId());
        }

        public static UserId_ FromExisting(string existingId)
        {
            var pattern = @"^[A-Z0-9]{4}-[A-Z0-9]{4}$";
            bool isValid = Regex.IsMatch(existingId.ToUpper(), pattern);

            var isGuid = Guid.TryParse(existingId, out var guid);
            if (!isValid) throw new ArgumentException();

            return new UserId_(existingId);
        }

        private UserId_() : this(string.Empty) { }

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
