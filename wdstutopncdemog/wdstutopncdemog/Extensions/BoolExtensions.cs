namespace wdstutopncdemog.Extensions;

public static class BoolExtensions
{
	public static string ToYN(this bool value)
		=> value ? "Y" : "N";
	public static string ToBitValue(this bool value)
		=> value ? "1" : "0";
}
