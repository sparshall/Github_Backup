using System;

namespace EA.Mulesoft.Extensions
{
    public static class StringExtensionMethods
    {
        public static string AppendIfNotExists(this string value, string suffix)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty; // Don't fail.
            }

            return $"{value}{(!value.EndsWith(suffix) ? suffix : string.Empty)}";
        }

        public static string PrependIfNotNullOrEmpty(this string value, string prefix)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty; // Don't fail.
            }

            return $"{prefix}{value}";
        }

        public static bool ToBoolean(this string value) => !string.IsNullOrEmpty(value) && string.Equals(value, "Y", StringComparison.OrdinalIgnoreCase);
    }
}
