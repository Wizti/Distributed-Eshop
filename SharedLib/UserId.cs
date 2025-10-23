using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLib
{
    public record UserId
    {
        public string Value { get; init; }

        private UserId(string value)
        {
            Value = value;
        }
        public static UserId CreateNew()
        {
            var id = Guid.NewGuid().ToString();

            return new UserId(id);
        }

        public static UserId FromExisting(string existingId)
        {
            var isGuid = Guid.TryParse(existingId, out var guid);
            if (!isGuid)
            {
                throw new ArgumentException("Id is not a valid GUID", nameof(existingId));
            }
            
            return new UserId(existingId);
        }

        private UserId() : this(string.Empty) { }
    }
}
