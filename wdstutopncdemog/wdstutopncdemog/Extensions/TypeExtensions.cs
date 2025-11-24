using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace wdstutopncdemog.Extensions;

public static class TypeExtensions
{
	public static IEnumerable<PropertyInfo> StringProperties(this Type type) 
		=> type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
			.Where(i => i.PropertyType == typeof(string) && i.CanWrite && i.CanRead)
			.AsEnumerable();

	public static int? GetMaxLength(this PropertyInfo propInfo, int? defaultValue = null)
		=> (propInfo.GetCustomAttributes(typeof(MaxLengthAttribute), false)
			.FirstOrDefault() as MaxLengthAttribute)?.Length ?? defaultValue;

}
