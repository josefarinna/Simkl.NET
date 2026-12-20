using System.Net.Http.Json;

#if NET6_0_OR_GREATER
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
#endif

namespace SimklNET
{
    /// <summary>Creates the JSON content of a request payload.</summary>
    internal static class JsonPayloadContent
    {
        /// <summary>
        /// Creates the JSON content of <paramref name="payload" /> with the serializer context of its declared type <typeparamref name="TPayload" />,
        /// so that it needs no reflection (Native AOT and trimming). Targets without source generation serialize it with reflection.
        /// </summary>
        /// <exception cref="NotSupportedException">Thrown, if <typeparamref name="TPayload" /> has no registered serializer context.</exception>
        internal static HttpContent Create<TPayload>(TPayload payload)
        {
#if NET6_0_OR_GREATER
            JsonTypeInfo<TPayload> typeInfo = GetTypeInfo<TPayload>();
#endif
#if NET8_0_OR_GREATER
            return JsonContent.Create(payload, typeInfo);
#elif NET6_0_OR_GREATER
            var content = new ByteArrayContent(JsonSerializer.SerializeToUtf8Bytes(payload, typeInfo));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
            return content;
#else
            return JsonContent.Create(payload, typeof(TPayload), options: Constants.Json.JsonOptions);
#endif
        }

#if NET6_0_OR_GREATER
        private static JsonTypeInfo<TPayload> GetTypeInfo<TPayload>()
            => JsonSerializerContextFactory.GetContext<TPayload>().GetTypeInfo(typeof(TPayload)) as JsonTypeInfo<TPayload>
                ?? throw new NotSupportedException($"Json type {typeof(TPayload).FullName} is not serializable by its json serializer context.");
#endif
    }
}
