#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    // The other responses of the anime endpoints have the models of the TV endpoints. See TVJsonSerializerContext.
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklAnimeDetails))]
    [JsonSerializable(typeof(SimklAnimeRelation))]
    [JsonSerializable(typeof(IReadOnlyList<SimklAnimeDetails>))]
    [JsonSerializable(typeof(IList<SimklAnimeDetails>))]
    internal sealed partial class AnimeJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
