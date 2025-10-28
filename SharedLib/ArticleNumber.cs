using System.Text.RegularExpressions;

namespace SharedLib
{
    public record ArticleNumber
    {
        public string Value { get; }

        private ArticleNumber(string value)
        {
            Value = value;
        }

        public static ArticleNumber CreateNew()
        {

            var time = DateTime.Now.ToString("HHmmssfff");
            var number = Guid.NewGuid().ToString("N")[..6].ToUpper();
            string value = $"{time}-{number}";

            return new ArticleNumber(value);
        }

        public static ArticleNumber FromExisting(string existingValue)
        {
            var pattern = @"^\d{9}-[A-Z0-9]{6}$";
            bool isValid = Regex.IsMatch(existingValue.ToUpper(), pattern);

            if (!isValid)
            {
                throw new ArgumentException("Value is not a valid ArticleNumber", nameof(existingValue));
            }

            return new ArticleNumber(existingValue);
        }

        private ArticleNumber() : this(string.Empty) { }
    }
}
