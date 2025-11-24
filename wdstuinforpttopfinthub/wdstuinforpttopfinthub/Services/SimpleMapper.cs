
using System.Reflection;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace wdstuinforpttopfinthub.Services;

public interface ISimpleMapper
{
    public TDestination Map<TSource, TDestination>(TSource source)
        where TSource : class
        where TDestination : new();

}

public class SimpleMapper : ISimpleMapper
{
    public TDestination Map<TSource, TDestination>(TSource source)
        where TSource : class
        where TDestination : new()
    {
        if (source == null)
            throw new ArgumentNullException($"The source (type: '{nameof(TSource)}') is null");

        TDestination destination = new();

        source.GetProperties().ForEach(src =>
            destination.GetProperties().ForEach(dest =>
            {
                if (!src.CanReadAndWrite() || src.Name != dest.Name)
                    return;
                if (src.IsAssignableTo(dest))
                {
                    try
                    {
                        dest.SetValue(destination, src.GetValue(source, null)!, null);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Mapper failed on PropertyName: {dest.Name}");
                    }
                }
            })
        );

        return destination;
    }
}
