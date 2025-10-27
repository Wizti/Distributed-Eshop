using System.ComponentModel.DataAnnotations;

namespace SharedLib
{
    public record PhoneNumber
    {
        public string Value { get; }

        private PhoneNumber(string value)
        {
            Value = value;
        }

        public static PhoneNumber Create(string value)
        {
            var phoneNumberAttribute = new PhoneAttribute();
            var isValid = phoneNumberAttribute.IsValid(value);
            if (!isValid)
                throw new ArgumentException("Input is not of valid phone number format.");
            return new PhoneNumber(value);
        }
    }
}
