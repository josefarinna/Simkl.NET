#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklAlternativeTitle))]
    [JsonSerializable(typeof(SimklCatalogItem))]
    [JsonSerializable(typeof(SimklErrorResponse))]
    [JsonSerializable(typeof(SimklExternalIDs))]
    [JsonSerializable(typeof(SimklExternalTitlePart))]
    [JsonSerializable(typeof(SimklIDs))]
    [JsonSerializable(typeof(SimklMovie))]
    [JsonSerializable(typeof(SimklNumberRange))]
    [JsonSerializable(typeof(SimklRating))]
    [JsonSerializable(typeof(SimklRatings))]
    [JsonSerializable(typeof(SimklShow))]
    [JsonSerializable(typeof(SimklMemo))]
    [JsonSerializable(typeof(SimklStudio))]
    [JsonSerializable(typeof(IReadOnlyList<SimklCatalogItem>))]
    [JsonSerializable(typeof(IList<SimklCatalogItem>))]
    internal sealed partial class GeneralJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
