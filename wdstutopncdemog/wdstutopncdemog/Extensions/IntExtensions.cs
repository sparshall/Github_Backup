
namespace wdstutopncdemog.Extensions;

public static class IntExtensions
{
    public static string ToSignificantDigitString(this int value, int significantDigits)
    {
        var s =  significantDigits < 1 
            ? $"{value}" 
            : string.Join(string.Empty, $"0000000000{value}".Reverse().Take(significantDigits).Reverse());

        return s ?? string.Empty;
    }

}
    
