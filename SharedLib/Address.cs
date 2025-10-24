using System.Text.RegularExpressions;

namespace SharedLib
{
    public record Address
    {
        public string Street { get; }
        public string PostalCode { get; }
        public string City { get; }
        private Address(string street, string postalCode, string city)
        {
            Street = street;
            PostalCode = postalCode;
            City = city;
        }

        public static Address Create(string street, string postalCode, string city)
        {
            if (!IsCityNameValid(city) || !IsPostalCodeValid(postalCode))
                throw new ArgumentException("One or more input parameters are of incorrect format.");
            postalCode = postalCode.Replace(" ", "");
            return new Address(street, postalCode, city);
        }

        private static bool IsPostalCodeValid(string input)
        {
            return Regex.IsMatch(input, @"^(?:\s *\d\s *){ 5}$");
        }

        private static bool IsCityNameValid(string input)
        {
            return Regex.IsMatch(input, @"^\p{L}+(?:[ -]\p{L}+)*$");
        }
    }
}
