using System.Globalization;

namespace SimklNET
{
    internal static class DateTimeExtensions
    {
        private const string SimklLongDateTimeFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";

        internal static string ToSimklLongDateTimeString(this DateTime value)
            => value.ToUniversalTime().ToString(SimklLongDateTimeFormat, CultureInfo.InvariantCulture);

        internal static string ToSimklCacheEfficientLongDateTimeString(this DateTime value)
        {
            DateTime dateTime = value.ToUniversalTime();
            return $"{dateTime.Year}-{dateTime.Month:00}-{dateTime.Day:00}T{dateTime.Hour:00}:00:00Z";
        }
    }
}
