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

        public static OrderNumber Create()
        {          
            var prefix = "ORD";  
            var number = Guid.NewGuid().ToString();
            string value = $"{prefix}-{number}";

            return new OrderNumber(value);
        }

        public static OrderNumber From(string value)
        {
            var GuidString = Guid.TryParse(value.Substring(4), out _);

            if (!GuidString)
            {
                throw new ArgumentException("Value is not a valid OrderNumber", nameof(value));
            }

            return new OrderNumber(value);
        }
    }
}
