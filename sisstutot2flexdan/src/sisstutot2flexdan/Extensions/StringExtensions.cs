using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sisstutot2flexdan.Extensions
{
    public static class StringExtensions
    {
        public static string Truncate(this string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        public static string RemovePunctuation(this string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return new string(value.Where(c => !char.IsPunctuation(c)).ToArray());
        }
    }
}
