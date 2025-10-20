using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SharedLib
{
    public record CategoryPrefix
    {
        public string Value { get; init; }
        private CategoryPrefix(string value)
        {
            Value = value;
        }

        public static CategoryPrefix Create(string value)
        {
            var upperValue = value.ToUpper();
            var pattern = @"^[A-Z0-9]{3}$";
            bool isValid = Regex.IsMatch(upperValue, pattern);
            if (!isValid) throw new ArgumentException("Category prefix must be 3 characters.");

            return new CategoryPrefix(upperValue);
        }
    }
}
