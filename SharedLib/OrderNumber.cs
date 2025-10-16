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
            var number = Guid.NewGuid().ToString();
            string value = $"{prefix}-{number}";

            return new OrderNumber(value);
        }

        public static OrderNumber FromExisting(string existingValue)
        {
            var GuidString = Guid.TryParse(existingValue.Substring(4), out _);

            if (!GuidString)
            {
                throw new ArgumentException("Value is not a valid OrderNumber", nameof(existingValue));
            }

            return new OrderNumber(existingValue);
        }
    }
}
