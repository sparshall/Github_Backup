using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace EA.Mulesoft.Extensions
{
    public static class CollectionExtensionMethods
    {
        public static void AddRange<T>(this IList<T> list, IEnumerable<T> values)
        {
            if (list == null || values == null)
            {
                return;
            }

            foreach (var value in values)
            {
                list.Add(value);
            }
        }

        public static void ForEach<T>(this IEnumerable<T> list, Action<T> action)
        {
            if (list == null)
            {
                return;
            }

            foreach (var item in list)
            {
                action(item);
            }
        }

        public static NameValueCollection AppendParameter(this NameValueCollection builder, string key, object value)
        {
            if (builder == null)
            {
                throw new ArgumentNullException(nameof(builder), "Parameter cannot be added to a null collection.");
            }

            builder.Add(key, value.ToString());

            return builder;
        }

        public static NameValueCollection AppendParameterIfCondition(this NameValueCollection builder, Func<bool> predicate, string key, object value)
        {
            if (builder == null)
            {
                throw new ArgumentNullException(nameof(builder), "Parameter cannot be added to a null collection.");
            }

            if (predicate())
            {
                builder.Add(key, value.ToString());
            }

            return builder;
        }
    }
}
