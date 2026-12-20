using System.Net.Http.Json;

#if NET6_0_OR_GREATER
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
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
            JsonTypeInfo<TPayload> typeInfo = GetTypeInfo<TPayload>(JsonSerializerContextFactory.GetContext<TPayload>());
#endif
#if NET8_0_OR_GREATER
            return JsonContent.Create(payload, typeInfo);
#elif NET6_0_OR_GREATER
            var content = new ByteArrayContent(JsonSerializer.SerializeToUtf8Bytes(payload, typeInfo));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
            return content;
#else
            return JsonContent.Create(payload, options: Constants.Json.JsonOptions);
#endif
        }

#if NET6_0_OR_GREATER
        /// <summary>Gets the type information of <typeparamref name="TPayload" /> from the given serializer context.</summary>
        /// <exception cref="NotSupportedException">
        /// Thrown, if the context has no type information of <typeparamref name="TPayload" />, i.e. the type is in the type set of the
        /// context in <see cref="JsonSerializerContextFactory" />, but not registered with <c>[JsonSerializable]</c> in the context.
        /// </exception>
        internal static JsonTypeInfo<TPayload> GetTypeInfo<TPayload>(JsonSerializerContext context)
            => context.GetTypeInfo(typeof(TPayload)) as JsonTypeInfo<TPayload>
                ?? throw new NotSupportedException($"Json type {typeof(TPayload).FullName} is not serializable by its json serializer context.");
#endif
    }
}
