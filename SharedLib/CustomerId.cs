using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLib
{
    public record CustomerId
    {
        public string Value { get; init; }

        private CustomerId(string value)
        {
            Value = value;
        }
        public static CustomerId Create()
        {
            var id = Guid.NewGuid().ToString();

            return new CustomerId(id);
        }

        public static CustomerId From(string id)
        {
            var isGuid = Guid.TryParse(id, out var guid);
            if (!isGuid)
            {
                throw new ArgumentException("Id is not a valid GUID", nameof(id));
            }
            
            return new CustomerId(id);
        }

        private CustomerId() : this(string.Empty) { }
    }
}
