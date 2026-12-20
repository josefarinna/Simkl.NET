#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklRandomItem))]
    [JsonSerializable(typeof(SimklSearchFileEpisode))]
    [JsonSerializable(typeof(SimklSearchFilePost))]
    [JsonSerializable(typeof(SimklSearchFileResult))]
    [JsonSerializable(typeof(SimklSearchIDResult))]
    [JsonSerializable(typeof(SimklSearchMALEntry))]
    [JsonSerializable(typeof(SimklSearchResult))]
    [JsonSerializable(typeof(IReadOnlyList<SimklRandomItem>))]
    [JsonSerializable(typeof(IList<SimklRandomItem>))]
    [JsonSerializable(typeof(IReadOnlyList<SimklSearchFileResult>))]
    [JsonSerializable(typeof(IReadOnlyList<SimklSearchIDResult>))]
    [JsonSerializable(typeof(IList<SimklSearchIDResult>))]
    [JsonSerializable(typeof(IReadOnlyList<SimklSearchResult>))]
    [JsonSerializable(typeof(IList<SimklSearchResult>))]
    internal sealed partial class SearchJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
