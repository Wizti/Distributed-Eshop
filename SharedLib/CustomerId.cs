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
        public static CustomerId CreateNew()
        {
            var id = Guid.NewGuid().ToString();

            return new CustomerId(id);
        }

        public static CustomerId FromExisting(string existingId)
        {
            var isGuid = Guid.TryParse(existingId, out var guid);
            if (!isGuid)
            {
                throw new ArgumentException("Id is not a valid GUID", nameof(existingId));
            }
            
            return new CustomerId(existingId);
        }

        private CustomerId() : this(string.Empty) { }
    }
}
