using System.Reflection;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace wdstuinforpttopfinthub.Services;

public static class Extensions
{
    public static List<PropertyInfo> GetProperties<TSource>(this TSource _, BindingFlags bindingFlags = BindingFlags.Public | BindingFlags.Instance)
        => typeof(TSource).GetProperties(bindingFlags).ToList();

    public static bool CanReadAndWrite(this PropertyInfo prop)
        => prop.CanRead && prop.CanWrite;

    public static bool TryParse<T>(this string input, out T? result)
    {
        result = default;
        try
        {
            if (!input.TryParse(typeof(T), out object? resultObj))
                return false;
            result = (T?)resultObj;
            return true;
        }
        catch { }
        return false;
    }

    public static bool TryParse(this string input, Type targetType, out dynamic? result)
    {
        result = default;
        bool isNullable = targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(Nullable<>);
        Type underlyingType = isNullable ? Nullable.GetUnderlyingType(targetType)! : targetType;

        if (underlyingType == typeof(int))
        {
            if (int.TryParse(input, out int intValue))
            {
                result = intValue;
                return true;
            }
        }
        else if (underlyingType == typeof(decimal))
        {
            if (decimal.TryParse(input, out decimal decimalValue))
            {
                result = decimalValue;
                return true;
            }
        }
        else if (underlyingType == typeof(DateTime))
        {
            if (DateTime.TryParse(input, out DateTime dateTimeValue))
            {
                result = dateTimeValue;
                return true;
            }
        }
        else if (underlyingType == typeof(bool))
        {
            if (input.TryParseBoolSpecial(out bool? boolValue))
            {
                result = boolValue;
                return true;
            }
        }
        else if (underlyingType == typeof(long))
        {
            if (long.TryParse(input, out long longValue))
            {
                result = longValue;
                return true;
            }
        }
        else
        {
            var converter = TypeDescriptor.GetConverter(underlyingType);
            if (converter != null && converter.IsValid(input))
            {
                try
                {
                    result = converter.ConvertFrom(input);
                    return true;
                }
                catch (Exception ex)
                {
                    throw new ArgumentOutOfRangeException($"{nameof(TryParse)} - {nameof(targetType)}: {targetType}", ex);
                }
            }
        }

        return false;
    }

    public static bool TryParseBoolSpecial(this string? source, out bool? value)
    {
        value = default;
        if (bool.TryParse(source, out bool boolValue))
        {
            value = boolValue;
            return true;
        }
        if (source is null)
            return false;

        string strValue = source!.Trim();
        try
        {
            value = strValue switch
            {
                "1" => true,
                "0" => false,
                "True" => true,
                "False" => false,
                _ => false
            };
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static bool IsAssignableTo(this PropertyInfo source, PropertyInfo destination)
    {
        bool isAssignable = destination.PropertyType.IsAssignableFrom(source.PropertyType);
        return isAssignable;
    }

    public static IEnumerable<PropertyInfo> StringProperties(this Type type)
        => type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(i => i.PropertyType == typeof(string) && i.CanWrite && i.CanRead)
            .AsEnumerable();

    public static int? GetMaxLength(this PropertyInfo propInfo, int? defaultValue = null)
        => (propInfo.GetCustomAttributes(typeof(MaxLengthAttribute), false)
            .FirstOrDefault() as MaxLengthAttribute)?.Length ?? defaultValue;

    public static Dictionary<string, PropertyInfo> GetPropertyInfoDictionary(this Type type)
        => new Dictionary<string, PropertyInfo>(
            type.StringProperties().Select(i => KeyValuePair.Create(i.Name, i)));

    public static string Truncate(this string? s, int length = int.MaxValue)
        => new string(s?.ToCharArray().Take(length).ToArray());

    public static TSource TruncateStringsToMaxLength<TSource>(this TSource source) where TSource : class//, new()
    {
        try
        {
            var properties = source.GetType().StringProperties();

            Dictionary<string, int> maxLengthIndex = properties
                .ToDictionary(p => p.Name, p => p.GetMaxLength() ?? int.MaxValue);

            properties.ToList().ForEach(i => i.SetValue(source, $"{i.GetValue(source)}".Truncate(maxLengthIndex[i.Name])));
            return source;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

}
