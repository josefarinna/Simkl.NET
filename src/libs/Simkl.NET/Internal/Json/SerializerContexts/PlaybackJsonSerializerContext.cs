#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklPlaybackEpisode))]
    [JsonSerializable(typeof(SimklPlaybackSession))]
    [JsonSerializable(typeof(IReadOnlyList<SimklPlaybackSession>))]
    [JsonSerializable(typeof(IList<SimklPlaybackSession>))]
    internal sealed partial class PlaybackJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
