#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklTrending))]
    [JsonSerializable(typeof(SimklTrendingGenre))]
    [JsonSerializable(typeof(IReadOnlyList<SimklTrendingGenre>))]
    [JsonSerializable(typeof(IList<SimklTrendingGenre>))]
    internal sealed partial class TrendingJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
