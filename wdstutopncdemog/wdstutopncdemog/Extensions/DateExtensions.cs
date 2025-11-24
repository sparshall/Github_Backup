
namespace wdstutopncdemog.Extensions
{
    public static class DateExtensions
    {
        public static string To_MM_dd_yyyy(this DateOnly dateOnly, string separator = "/")
        {
            string month = $"{dateOnly.Month.ToSignificantDigitString(2)}";
            string day = $"{dateOnly.Day.ToSignificantDigitString(2)}";
            string year = $"{dateOnly.Year.ToSignificantDigitString(4)}";

            return $"{month}{separator}{day}{separator}{year}";
        }
        public static string To_MM_dd_yyyy(this DateTime date, string separator = "/")
            => DateOnly.FromDateTime(date).To_MM_dd_yyyy(separator);

        public static string To_MM_dd_yyyy(this DateTimeOffset date, string separator = "/") 
            => date.DateTime.To_MM_dd_yyyy(separator);

        public static string To_MM_dd_yyyy(this DateTimeOffset? date, string separator = "/") =>
            date == null ? string.Empty : date.Value.DateTime.To_MM_dd_yyyy(separator);
    }
}
