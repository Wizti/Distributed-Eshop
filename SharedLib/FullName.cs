using System.Text.RegularExpressions;

namespace SharedLib
{
    public record FullName
    {
        public string FirstName { get; }
        public string LastName { get; }
        private FullName(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public static FullName Create(string firstName, string lastName)
        {
            // validation
            if (!IsNameValid(firstName) || !IsNameValid(lastName))
                throw new ArgumentException("One or more input parameters have invalid formats.");
            return new FullName(firstName, lastName);
        }

        private static bool IsNameValid(string input)
        {
            return Regex.IsMatch(input, @"^\p{L}+(-\p{L}+)*$");
        }
    }
}
