#if NET6_0_OR_GREATER
namespace SimklNET.Json
{
    public sealed class JsonSerializerContextFactoryTests
    {
        [Fact]
        public void TestGetContextForRegisteredType()
            => JsonSerializerContextFactory.GetContext<SimklMovie>().GetTypeInfo(typeof(SimklMovie)).ShouldNotBeNull();

        // The context of a list serializes the list itself, not only its items.
        [Theory]
        [InlineData(typeof(IReadOnlyList<SimklMovieDetails>))]
        [InlineData(typeof(IList<SimklSyncWatchedLookupItem>))]
        public void TestGetContextForRegisteredListType(Type type)
            => JsonSerializerContextFactory.GetContext(type).GetTypeInfo(type).ShouldNotBeNull();

        // The types, which only models of a context contain, are serialized by that context too.
        [Theory]
        [InlineData(typeof(IReadOnlyList<SimklCalendarEntry>))]
        [InlineData(typeof(IReadOnlyDictionary<uint, SimklCatalogItem>))]
        [InlineData(typeof(IReadOnlyList<string>))]
        public void TestGetContextForContainedType(Type type)
            => JsonSerializerContextFactory.GetContext(type).GetTypeInfo(type).ShouldNotBeNull();

        [Fact]
        public void TestGetContextReturnsCachedContext()
            => JsonSerializerContextFactory.GetContext<SimklShow>().ShouldBeSameAs(JsonSerializerContextFactory.GetContext<SimklShow>());

        [Fact]
        public void TestGetContextThrowsForUnregisteredType()
            => Should.Throw<NotSupportedException>(() => JsonSerializerContextFactory.GetContext<JsonSerializerContextFactoryTests>())
                .Message.ShouldContain(typeof(JsonSerializerContextFactoryTests).FullName!);

        // A context, which the factory doesn't know, would never be used.
        [Fact]
        public void TestContextsContainEveryContextOfTheLibrary()
        {
            string[] contextTypes =
            [
                .. JsonSerializerContextTestUtility.GetContextTypes()
                    .Select(type => type.Name)
                    .OrderBy(name => name, StringComparer.Ordinal)
            ];

            string[] factoryContextTypes =
            [
                .. JsonSerializerContextFactory.Contexts
                    .Select(context => context.GetType().Name)
                    .OrderBy(name => name, StringComparer.Ordinal)
            ];

            contextTypes.ShouldNotBeEmpty();
            factoryContextTypes.ShouldBe(contextTypes);
        }

        // GetContext is called with the root type of each request body and response: the factory must find every type of
        // the contexts, and in a context, which serializes it.
        [Fact]
        public void TestGetContextFindsEveryTypeOfTheContexts()
        {
            Type[] types = [.. JsonSerializerContextTestUtility.GetSerializableTypes()];
            types.ShouldNotBeEmpty();

            string[] typesNotFound =
            [
                .. types
                    .Where(type => !HasTypeInfoInFactoryContext(type))
                    .Select(type => type.FullName!)
                    .OrderBy(name => name, StringComparer.Ordinal)
            ];

            typesNotFound.ShouldBeEmpty();
        }

        // The serializer contexts are created by the factory with the options of the library (naming policy and converters),
        // so they are internal: their Default instances have neither.
        [Fact]
        public void TestContextsAreInternal()
        {
            Type[] contextTypes = [.. JsonSerializerContextTestUtility.GetContextTypes()];

            contextTypes.ShouldNotBeEmpty();
            contextTypes.Where(type => type.IsPublic).Select(type => type.Name).ShouldBeEmpty();
        }

        private static bool HasTypeInfoInFactoryContext(Type type)
        {
            try
            {
                return JsonSerializerContextFactory.GetContext(type).GetTypeInfo(type) != null;
            }
            catch (NotSupportedException)
            {
                return false;
            }
        }
    }
}
#endif
