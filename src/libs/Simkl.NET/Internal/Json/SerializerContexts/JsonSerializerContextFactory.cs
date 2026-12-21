#if NET6_0_OR_GREATER
using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// Finds the source generated <see cref="JsonSerializerContext" />, which serializes a type.
    /// <para>
    /// The contexts are asked for the type with <see cref="JsonSerializerContext.GetTypeInfo(Type)" />, which returns its metadata
    /// for the types registered with <c>[JsonSerializable]</c> and the types they contain, so a model only needs to be registered
    /// in its context. The context found for each type is cached.
    /// </para>
    /// </summary>
    internal static class JsonSerializerContextFactory
    {
        // NOTE: JsonSerializerOptions needs to be copied, because the constructor
        //       of JsonSerializerContext makes JsonSerializerOptions readonly,
        //       which results in InvalidOperationException on multiple calls.
        //       Therefore each JsonSerializerContext gets it's own copied JsonSerializerOptions instance.
        //       All contexts have the same options, so a type contained in several contexts is serialized the same way by each.
        private static readonly JsonSerializerContext[] s_jsonSerializerContexts =
        [
            new AuthenticationJsonSerializerContext(CreateOptions()),
            new GeneralJsonSerializerContext(CreateOptions()),
            new SyncJsonSerializerContext(CreateOptions()),
            new TrendingJsonSerializerContext(CreateOptions()),
            new CalendarJsonSerializerContext(CreateOptions()),
            new RedirectJsonSerializerContext(CreateOptions()),
            new ScrobbleJsonSerializerContext(CreateOptions()),
            new PlaybackJsonSerializerContext(CreateOptions()),
            new SearchJsonSerializerContext(CreateOptions()),
            new CustomListJsonSerializerContext(CreateOptions()),
            new RatingsJsonSerializerContext(CreateOptions()),
            new UserJsonSerializerContext(CreateOptions()),
            new ChangesJsonSerializerContext(CreateOptions()),
            new TVJsonSerializerContext(CreateOptions()),
            new AnimeJsonSerializerContext(CreateOptions()),
            new MoviesJsonSerializerContext(CreateOptions())
        ];

        private static readonly ConcurrentDictionary<Type, JsonSerializerContext> s_contextsByType = new();

        /// <summary>The contexts, which serialize the models of the library.</summary>
        internal static IReadOnlyList<JsonSerializerContext> Contexts => s_jsonSerializerContexts;

        /// <summary>Gets the context, which serializes <typeparamref name="TJsonObjectType" />.</summary>
        /// <exception cref="NotSupportedException">Thrown, if no context serializes the type.</exception>
        internal static JsonSerializerContext GetContext<TJsonObjectType>() => GetContext(typeof(TJsonObjectType));

        /// <summary>Gets the context, which serializes <paramref name="jsonObjectType" />.</summary>
        /// <exception cref="NotSupportedException">Thrown, if no context serializes the type.</exception>
        internal static JsonSerializerContext GetContext(Type jsonObjectType)
        {
            if (s_contextsByType.TryGetValue(jsonObjectType, out JsonSerializerContext? context))
                return context;

            // A type, which no context serializes, is not cached: it is an error of the library, not a type requested again.
            context = FindContext(jsonObjectType)
                ?? throw new NotSupportedException($"Json type {jsonObjectType.FullName} has no registered json serializer context.");

            return s_contextsByType.GetOrAdd(jsonObjectType, context);
        }

        private static JsonSerializerContext? FindContext(Type jsonObjectType)
        {
            foreach (JsonSerializerContext context in s_jsonSerializerContexts)
            {
                if (context.GetTypeInfo(jsonObjectType) != null)
                    return context;
            }

            return null;
        }

        private static JsonSerializerOptions CreateOptions() => new(Constants.Json.JsonOptions);
    }
}
#endif
