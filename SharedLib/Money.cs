using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLib
{
    public record Money
    {
        public decimal Value { get; init; }

        public static Money Create(decimal value)
        {
            if(value < 0)
            {
                // Add return ?
                throw new ArgumentException("Value cannot be negative", nameof(value));
            }
            return new Money { Value = value };
        }

        private Money() { }
    }
}
