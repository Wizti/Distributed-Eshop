using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLib
{
    public record Quantity
    {
        public int Value { get; init; }
        public static Quantity Create(int value)
        {
            if(value < 0)
            {
                throw new FormatException("Value cannot be negative");
            }
            return new Quantity { Value = value };
        }
    }
}
