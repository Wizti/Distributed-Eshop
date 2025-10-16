using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLib
{

    // ANVÄNDS INTE.. vi kör med Quantity direkt i Stockmodel, ta bort sen.
    public record Stock
    {
        public required Quantity Value { get; init; }

        public static Stock Create(Quantity quantity)
        {
            return new Stock { Value = quantity };
        }
    }
}
