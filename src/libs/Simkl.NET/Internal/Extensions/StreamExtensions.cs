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
            // The context of the list itself: the context of an item doesn't need to serialize its list.
            JsonSerializerContext jsonSerializerContext = JsonSerializerContextFactory.GetContext<IReadOnlyList<TJsonObjectType>>();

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
            // The kind of the response is only known from its first token, so the content is read into memory and then only parsed
            // once: an array is deserialized directly, without a JsonDocument.
            using var buffer = new MemoryStream();
#if NET5_0_OR_GREATER
            await stream.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
#else
            await stream.CopyToAsync(buffer, 81920, cancellationToken).ConfigureAwait(false);
#endif
            var json = new ReadOnlySpan<byte>(buffer.GetBuffer(), 0, (int)buffer.Length);

            // Unlike reading the stream, the reader and the serializer don't skip a UTF-8 BOM in a span.
            if (json.StartsWith(Utf8BOM))
                json = json.Slice(Utf8BOM.Length);

            var reader = new Utf8JsonReader(json);
            reader.Read();

            return reader.TokenType switch
            {
                // An array or an object is never deserialized to null.
                JsonTokenType.StartArray when !IsEmptyArray(ref reader) => Deserialize<IReadOnlyList<TJsonObjectType>>(json)!,
                JsonTokenType.StartObject when !HasErrorProperty(ref reader) => [Deserialize<TJsonObjectType>(json)!],
                _ => []
            };
        }

        private static ReadOnlySpan<byte> Utf8BOM => [0xEF, 0xBB, 0xBF];

        /// <summary>
        /// Whether the array, at whose start the reader is, is empty and the end of the JSON. Invalid content after it throws a
        /// <see cref="JsonException" />.
        /// </summary>
        private static bool IsEmptyArray(ref Utf8JsonReader reader)
            => reader.Read() && reader.TokenType == JsonTokenType.EndArray && !reader.Read();

        /// <summary>
        /// Whether the object, at whose start the reader is, has an <c>error</c> property. The whole JSON is read, so invalid or
        /// truncated JSON, also after the object, throws a <see cref="JsonException" />.
        /// </summary>
        private static bool HasErrorProperty(ref Utf8JsonReader reader)
        {
            bool hasErrorProperty = false;

            while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
            {
                hasErrorProperty |= reader.ValueTextEquals("error"u8);
                reader.Read();
                reader.Skip();
            }

            // Like after an empty array, only the end of the JSON may follow the object: anything else throws here.
            reader.Read();

            return hasErrorProperty;
        }

        /// <summary>Deserializes JSON to <typeparamref name="TResult" /> with the serializer context of <typeparamref name="TResult" />.</summary>
        private static TResult? Deserialize<TResult>(ReadOnlySpan<byte> json) where TResult : class
#if NET6_0_OR_GREATER
            => JsonSerializer.Deserialize(json, typeof(TResult), JsonSerializerContextFactory.GetContext<TResult>()) as TResult;
#else
            => JsonSerializer.Deserialize<TResult>(json, Constants.Json.JsonOptions);
#endif
    }
}
