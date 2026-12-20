#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklCalendar))]
    [JsonSerializable(typeof(SimklCalendarEntry))]
    [JsonSerializable(typeof(SimklCalendarEpisode))]
    internal sealed partial class CalendarJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
