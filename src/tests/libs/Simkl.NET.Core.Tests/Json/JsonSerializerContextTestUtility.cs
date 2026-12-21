#if NET6_0_OR_GREATER
using System.Text.Json.Serialization;

namespace SimklNET.Json
{
    /// <summary>Reads the serializer contexts of the library.</summary>
    internal static class JsonSerializerContextTestUtility
    {
        /// <summary>Gets the serializer contexts of the library.</summary>
        internal static IEnumerable<Type> GetContextTypes()
            => typeof(SimklClient).Assembly.GetTypes().Where(type => type.IsSubclassOf(typeof(JsonSerializerContext)));

        /// <summary>Gets the types of the <c>[JsonSerializable]</c> attributes of a serializer context.</summary>
        internal static IEnumerable<Type> GetSerializableTypes(Type contextType)
            => contextType.GetCustomAttributesData()
                .Where(attribute => attribute.AttributeType == typeof(JsonSerializableAttribute))
                .Select(attribute => (Type)attribute.ConstructorArguments[0].Value!);

        /// <summary>Gets the types of all serializer contexts, including the collections.</summary>
        internal static IEnumerable<Type> GetSerializableTypes()
            => GetContextTypes().SelectMany(GetSerializableTypes).Distinct();

        /// <summary>Gets the models of all serializer contexts: their types, which are not collections.</summary>
        internal static IEnumerable<Type> GetSerializableModelTypes()
            => GetSerializableTypes().Where(type => !type.IsGenericType && type != typeof(string));
    }
}
#endif
