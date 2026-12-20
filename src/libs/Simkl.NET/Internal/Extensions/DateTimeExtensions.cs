using System.Globalization;

namespace SimklNET
{
    internal static class DateTimeExtensions
    {
        private const string SimklLongDateTimeFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";

        /// <summary>
        /// Gets the value in UTC. A local time is converted, and a time without a kind (<see cref="DateTimeKind.Unspecified" />) is
        /// read as UTC, like the dates of the library and those, which the serializer writes without an offset: converting it
        /// would shift it by the time zone of the machine.
        /// </summary>
        internal static DateTime ToSimklUniversalTime(this DateTime value)
            => value.Kind switch
            {
                DateTimeKind.Local => value.ToUniversalTime(),
                DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
                _ => value
            };

        internal static string ToSimklLongDateTimeString(this DateTime value)
            => value.ToSimklUniversalTime().ToString(SimklLongDateTimeFormat, CultureInfo.InvariantCulture);

        internal static string ToSimklCacheEfficientLongDateTimeString(this DateTime value)
        {
            DateTime dateTime = value.ToSimklUniversalTime();
            return $"{dateTime.Year}-{dateTime.Month:00}-{dateTime.Day:00}T{dateTime.Hour:00}:00:00Z";
        }
    }
}