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

        /// <summary>
        /// Reads the items of a response, which is an array of items, a single item, <c>null</c> or an object with an <c>error</c>
        /// (e.g. <c>{"error":"not_found"}</c>). <c>null</c> and errors have no items.
        /// </summary>
        internal static async Task<IReadOnlyList<TJsonObjectType>> ReadAsJsonItemsAsync<TJsonObjectType>(this Stream stream,
            CancellationToken cancellationToken = default) where TJsonObjectType : class
        {
            const string ErrorPropertyName = "error";

            using JsonDocument document = await JsonDocument.ParseAsync(stream, default, cancellationToken).ConfigureAwait(false);
            JsonElement root = document.RootElement;

            return root.ValueKind switch
            {
                JsonValueKind.Array => Deserialize<TJsonObjectType, IReadOnlyList<TJsonObjectType>>(root) ?? [],
                JsonValueKind.Object when !root.TryGetProperty(ErrorPropertyName, out _)
                    => Deserialize<TJsonObjectType, TJsonObjectType>(root) is TJsonObjectType item ? [item] : [],
                _ => []
            };
        }

        /// <summary>Deserializes an element to <typeparamref name="TResult" /> with the serializer context of <typeparamref name="TJsonObjectType" />.</summary>
        private static TResult? Deserialize<TJsonObjectType, TResult>(JsonElement element) where TResult : class
#if NET6_0_OR_GREATER
            => element.Deserialize(typeof(TResult), JsonSerializerContextFactory.GetContext<TJsonObjectType>()) as TResult;
#else
            => JsonSerializer.Deserialize<TResult>(element.GetRawText(), Constants.Json.JsonOptions);
#endif
    }
}
