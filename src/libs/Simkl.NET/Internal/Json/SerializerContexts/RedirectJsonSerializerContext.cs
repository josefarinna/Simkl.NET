#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklRedirect))]
    public sealed partial class RedirectJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
