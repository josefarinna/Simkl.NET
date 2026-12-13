#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklErrorResponse))]
    [JsonSerializable(typeof(SimklIDs))]
    [JsonSerializable(typeof(SimklMovie))]
    [JsonSerializable(typeof(SimklShow))]
    [JsonSerializable(typeof(SimklMemo))]
    public sealed partial class GeneralJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
