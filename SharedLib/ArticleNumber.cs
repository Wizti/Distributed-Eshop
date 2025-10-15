using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SharedLib
{
    public record ArticleNumber
    {
        public string Value { get; init; }

        private ArticleNumber(string value)
        {
            Value = value;
        }

        public static ArticleNumber Create(string prefix)
        {
            var rnd = new Random();
            var date = DateTime.Now.ToString("yyyyMMdd");
            var number = Guid.NewGuid().ToString("N")[..6].ToUpper();

            string value = $"{prefix}-{date}-{number}";

            return new ArticleNumber(value);
        }

        private ArticleNumber () {}
    }
}
