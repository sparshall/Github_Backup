using System.Reflection;

namespace wdstuinforpttopfinthub.Services;

public interface ICommonTypedMapper<TSource, TDestination>
    where TSource : class
    where TDestination : new()
{
    public TDestination Map(TSource source);
}

public class CommonTypedMapper<TSource, TDestination>
    : ICommonTypedMapper<TSource, TDestination>
    where TSource : class
    where TDestination : new()
{
    public TDestination Map(TSource source)
    {
        if (source == null)
            throw new ArgumentNullException($"The source (type: '{nameof(TSource)}') is null");
        
        destination = new();

        source.GetProperties().ForEach(srcPi =>
            destination.GetProperties().ForEach(destPi => Assign(source, destination, destPi, srcPi)));

        return destination;
    }

    private void Assign(TSource source, TDestination destination, PropertyInfo destPi, PropertyInfo srcPi)
    {
        if (!srcPi.CanRead || !destPi.CanWrite || srcPi!.Name != destPi!.Name || srcPi.Name == "UniversalID" && srcPi.Name.Length == 0)
            return;
        Exception? ex;
        if (!TrySet(destPi.PropertyType, source, destination, destPi, srcPi, out ex))
            throw ex!;
    }

    private bool TrySet(Type type, TSource source, TDestination destination, PropertyInfo dest, PropertyInfo src, out Exception? exception)
    {
        bool success = false;
        exception = null;
        try
        {
            object? srcVal = src.GetValue(source);
            string strVal = $"{srcVal}";
            if (string.IsNullOrEmpty(strVal))
                return true;
            object? value;
            success = strVal.TryParse(type, out value);
            if (success)
                success = TrySetWithAction(() => dest.SetValue(destination, value, null), dest.Name, out exception);
        }
        catch (Exception ex)
        {
            exception = except(dest.Name, ex);
        }
        return success;
    }

    private bool TrySetWithAction(Action? predicate, string destinationPropertyInfoName, out Exception? exception)
    {
        bool success = false;
        exception = null;
        try
        {
            if (predicate != null)
                predicate.Invoke();
            success = true;
        }
        catch (Exception ex)
        {
            exception = except(destinationPropertyInfoName, ex);
        }
        return success;
    }

    private TDestination? destination;
    private Exception except(string name, Exception? ex)
        => new Exception($"Mapper failed on PropertyName: {name}", ex);
}
