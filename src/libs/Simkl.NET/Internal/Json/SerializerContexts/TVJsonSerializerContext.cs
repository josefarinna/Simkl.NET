#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklAiringEpisode))]
    [JsonSerializable(typeof(SimklAiringItem))]
    [JsonSerializable(typeof(SimklAiringSchedule))]
    [JsonSerializable(typeof(SimklBrowseItem))]
    [JsonSerializable(typeof(SimklEpisode))]
    [JsonSerializable(typeof(SimklFranchise))]
    [JsonSerializable(typeof(SimklListStats))]
    [JsonSerializable(typeof(SimklRelatedItem))]
    [JsonSerializable(typeof(SimklShowDetails))]
    [JsonSerializable(typeof(SimklTrailer))]
    [JsonSerializable(typeof(IReadOnlyList<SimklAiringItem>))]
    [JsonSerializable(typeof(IList<SimklAiringItem>))]
    [JsonSerializable(typeof(IReadOnlyList<SimklBrowseItem>))]
    [JsonSerializable(typeof(IList<SimklBrowseItem>))]
    [JsonSerializable(typeof(IReadOnlyList<SimklEpisode>))]
    [JsonSerializable(typeof(IList<SimklEpisode>))]
    [JsonSerializable(typeof(IReadOnlyList<SimklShowDetails>))]
    [JsonSerializable(typeof(IList<SimklShowDetails>))]
    internal sealed partial class TVJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
