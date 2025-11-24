using System;
using System.Reflection;
using Newtonsoft.Json;

namespace EA.Mulesoft.Extensions
{
    public static class ClassExtensionMethods
    {
        public static string NameFromJsonProperty<T>(this T value, string propertyName)
            where T : class
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                throw new ArgumentNullException(nameof(propertyName), "Property name must be supplied.");
            }

            if (value == null)
            {
                return propertyName;
            }

            var propertyInfo = value.GetType().GetProperty(propertyName);
            if (propertyInfo == null)
            {
                throw new ArgumentException("The specified property does not exist.", nameof(propertyName));
            }

            var attribute = propertyInfo.GetCustomAttribute<JsonPropertyAttribute>(false);

            return (attribute?.PropertyName ?? propertyInfo.Name);
        }
    }
}
