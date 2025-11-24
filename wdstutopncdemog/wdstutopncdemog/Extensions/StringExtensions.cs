
namespace wdstutopncdemog.Extensions;

public static class StringExtensions
{
	public static string RightString(this string s, int charCount) 
        => string.Join(string.Empty, s.ToCharArray().Reverse().Take(charCount).Reverse());

    public static string Truncate(this string? s, int length = int.MaxValue)
        => new string(s?.ToCharArray().Take(length).ToArray());

    public static string RemoveNonDigits(this string s)
        => s is null ? string.Empty : new (s!.Where(char.IsDigit).ToArray());
    
    public static TSource TruncateStringsToMaxLength<TSource>(this TSource source) where TSource : class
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
