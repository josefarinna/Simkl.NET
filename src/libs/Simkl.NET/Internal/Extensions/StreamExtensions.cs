using System.Text.Json;

#if NET6_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace SimklNET
{
    internal static class StreamExtensions
    {
        internal static async Task<TJsonObjectType?> ReadAsJsonAsync<TJsonObjectType>(this Stream stream,
            CancellationToken cancellationToken = default) where TJsonObjectType : class
        {
#if NET6_0_OR_GREATER
            JsonSerializerContext jsonSerializerContext = JsonSerializerContextFactory.GetContext<TJsonObjectType>();

            return await JsonSerializer.DeserializeAsync(stream, typeof(TJsonObjectType),
                jsonSerializerContext, cancellationToken).ConfigureAwait(false) as TJsonObjectType;
#else
            return await JsonSerializer.DeserializeAsync<TJsonObjectType>(stream,
                Constants.Json.JsonOptions, cancellationToken).ConfigureAwait(false);
#endif
        }

        internal static async Task<IReadOnlyList<TJsonObjectType>?> ReadAsJsonArrayAsync<TJsonObjectType>(this Stream stream,
            CancellationToken cancellationToken = default)
        {
#if NET6_0_OR_GREATER
            JsonSerializerContext jsonSerializerContext = JsonSerializerContextFactory.GetContext<TJsonObjectType>();

            return await JsonSerializer.DeserializeAsync(stream, typeof(IReadOnlyList<TJsonObjectType>),
                jsonSerializerContext, cancellationToken).ConfigureAwait(false) as IReadOnlyList<TJsonObjectType>;
#else
            return await JsonSerializer.DeserializeAsync<IReadOnlyList<TJsonObjectType>>(stream,
                Constants.Json.JsonOptions, cancellationToken).ConfigureAwait(false);
#endif
        }
    }
}
