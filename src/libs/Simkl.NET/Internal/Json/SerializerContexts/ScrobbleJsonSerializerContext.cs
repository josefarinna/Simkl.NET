#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklScrobble))]
    [JsonSerializable(typeof(SimklScrobbleEpisode))]
    [JsonSerializable(typeof(SimklScrobblePost))]
    internal sealed partial class ScrobbleJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
