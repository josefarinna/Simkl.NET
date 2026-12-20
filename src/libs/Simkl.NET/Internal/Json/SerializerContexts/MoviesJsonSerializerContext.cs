#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    // The movies of a genre have the models of the TV endpoints. See TVJsonSerializerContext.
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklMovieDetails))]
    [JsonSerializable(typeof(SimklMovieRelease))]
    [JsonSerializable(typeof(SimklMovieReleases))]
    [JsonSerializable(typeof(IReadOnlyList<SimklMovieDetails>))]
    [JsonSerializable(typeof(IList<SimklMovieDetails>))]
    internal sealed partial class MoviesJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
