#if NET6_0_OR_GREATER
namespace SimklNET.Json
{
    public sealed class JsonSerializerContextFactoryTests
    {
        [Fact]
        public void TestGetContextForRegisteredType()
            => JsonSerializerContextFactory.GetContext<SimklMovie>().ShouldNotBeNull();

        [Fact]
        public void TestGetContextThrowsForUnregisteredType()
            => Should.Throw<NotSupportedException>(() => JsonSerializerContextFactory.GetContext<JsonSerializerContextFactoryTests>())
                .Message.ShouldContain(typeof(JsonSerializerContextFactoryTests).FullName!);

        // GetContext<T>() is called with the root type of each request and response: the factory must find every model of
        // the contexts, and in a context, which serializes it.
        [Fact]
        public void TestGetContextFindsEveryModelOfTheContexts()
        {
            string[] modelsNotFound =
            [
                .. JsonSerializerContextTestUtility.GetSerializableModelTypes()
                    .Where(type => !HasTypeInfoInFactoryContext(type))
                    .Select(type => type.Name)
                    .OrderBy(name => name, StringComparer.Ordinal)
            ];

            modelsNotFound.ShouldBeEmpty();
        }

        // A type, which the factory registers for a context, must be in that context too.
        [Fact]
        public void TestGetContextReturnsContextsWhichSerializeTheType()
        {
            Type[] factoryTypes = [.. typeof(SimklClient).Assembly.GetTypes().Where(type => !type.IsGenericTypeDefinition && HasFactoryContext(type))];
            factoryTypes.ShouldNotBeEmpty();

            string[] typesNotInContext =
            [
                .. factoryTypes
                    .Where(type => !HasTypeInfoInFactoryContext(type))
                    .Select(type => type.Name)
                    .OrderBy(name => name, StringComparer.Ordinal)
            ];

            typesNotInContext.ShouldBeEmpty();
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

        private static bool HasFactoryContext(Type type)
        {
            try
            {
                JsonSerializerContextTestUtility.GetContext(type);
                return true;
            }
            catch (NotSupportedException)
            {
                return false;
            }
        }

        private static bool HasTypeInfoInFactoryContext(Type type)
            => HasFactoryContext(type) && JsonSerializerContextTestUtility.GetContext(type).GetTypeInfo(type) != null;
    }
}
#endif
