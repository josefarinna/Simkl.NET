#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklAuthorization))]
    [JsonSerializable(typeof(SimklAuthorizationPollPost))]
    [JsonSerializable(typeof(SimklAuthorizationPost))]
    [JsonSerializable(typeof(SimklAuthorizationRefreshPost))]
    [JsonSerializable(typeof(SimklAuthorizationRevokePost))]
    [JsonSerializable(typeof(SimklDevice))]
    [JsonSerializable(typeof(SimklDevicePost))]
    public sealed partial class AuthenticationJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
