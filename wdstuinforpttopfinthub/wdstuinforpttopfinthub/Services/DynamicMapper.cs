using System.Reflection;
using wdstuinforpttopfinthub.Models;

namespace wdstuinforpttopfinthub.Services;

public interface IDynamicMapper<TSource, TDestination>
    where TSource : class
    where TDestination : new()
{
    public TDestination Map(TSource source, IEnumerable<CustomPropertyTransform>? propertyTransforms = null);
}

public class DynamicMapper<TSource, TDestination>
    : IDynamicMapper<TSource, TDestination>
    where TSource : class
    where TDestination : new()
{
    public TDestination Map(TSource source, IEnumerable<CustomPropertyTransform>? propertyTransforms = null)
    {
        if (source == null)
            throw new ArgumentNullException($"The source (type: '{nameof(TSource)}') is null");

        destination = new();

        source.GetProperties().ForEach(srcPi =>
            destination.GetProperties().ForEach(destPi => Assign(source, destination, destPi, srcPi, propertyTransforms)));

        return destination;
    }


    private void Assign(TSource source, TDestination destination, PropertyInfo destPi, PropertyInfo srcPi
        , IEnumerable<CustomPropertyTransform>? propertyTransforms)
    {
        if (!srcPi.CanRead || !destPi.CanWrite || srcPi!.Name != destPi!.Name)
            return;
        Exception? ex;
        if (!TrySet(destPi.PropertyType, source, destination, destPi, srcPi, propertyTransforms, out ex))
            throw ex!;
    }

    private bool TrySet(Type type, TSource source, TDestination destination, PropertyInfo dest, PropertyInfo src
        , IEnumerable<CustomPropertyTransform>? propertyTransforms, out Exception? exception)
    {

        bool success = false;
        exception = null;
        try
        {
            object? srcVal = src.GetValue(source);
            string strVal = $"{srcVal}";
            if (string.IsNullOrEmpty(strVal))
                return true;


            if (TryMapViaTransforms(strVal, destination, dest, src, propertyTransforms, out dynamic? tValue))
            {
                success = TrySetWithAction(() => dest.SetValue(destination, tValue, null), dest.Name, out exception);
                return true;
            }

            object? objectValue;

            success = strVal.TryParse(type, out objectValue);
            if (success)
                success = TrySetWithAction(() => dest.SetValue(destination, objectValue, null), dest.Name, out exception);
        }
        catch (Exception ex)
        {
            exception = except(dest.Name, ex);
        }
        return success;
    }

    private bool TryMapViaTransforms(string strVal, TDestination destination, PropertyInfo dest, PropertyInfo src
        , IEnumerable<CustomPropertyTransform>? propertyTransforms, out dynamic? value)
    {
        value = default;
        if (propertyTransforms is null)
            return false;

        if (!propertyTransforms!.Any(i => i.SourceName == src.Name))
            return false;

        CustomPropertyTransform xForm = propertyTransforms!.First(i => i.SourceName == src.Name);
        if (xForm.DestinationName != dest.Name)
            return false;

        bool success = strVal.TryParse(xForm.DestinationType, out object? objValue);
        if (success)
            if (!TrySetWithAction(() => dest.SetValue(destination, objValue, null), dest.Name, out Exception? exception))
                throw exception!;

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
