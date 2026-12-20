#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklWatchlistRatings))]
    [JsonSerializable(typeof(SimklWatchlistRating))]
    [JsonSerializable(typeof(IReadOnlyList<SimklWatchlistRatings>))]
    [JsonSerializable(typeof(IList<SimklWatchlistRatings>))]
    internal sealed partial class RatingsJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
