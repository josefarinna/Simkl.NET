#if NET6_0_OR_GREATER
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text.Json.Serialization;

namespace SimklNET.Json
{
    /// <summary>Reads the serializer contexts of the library and the factory, which selects them.</summary>
    internal static class JsonSerializerContextTestUtility
    {
        private static readonly MethodInfo s_getContextMethod = typeof(JsonSerializerContextFactory).GetMethod(
            nameof(JsonSerializerContextFactory.GetContext), BindingFlags.Static | BindingFlags.NonPublic)!;

        /// <summary>Gets the serializer contexts of the library.</summary>
        internal static IEnumerable<Type> GetContextTypes()
            => typeof(SimklClient).Assembly.GetTypes().Where(type => type.IsSubclassOf(typeof(JsonSerializerContext)));

        /// <summary>Gets the types of the <c>[JsonSerializable]</c> attributes of a serializer context.</summary>
        internal static IEnumerable<Type> GetSerializableTypes(Type contextType)
            => contextType.GetCustomAttributesData()
                .Where(attribute => attribute.AttributeType == typeof(JsonSerializableAttribute))
                .Select(attribute => (Type)attribute.ConstructorArguments[0].Value!);

        /// <summary>Gets the models of all serializer contexts: their types, which are not collections.</summary>
        internal static IEnumerable<Type> GetSerializableModelTypes()
            => GetContextTypes().SelectMany(GetSerializableTypes).Where(type => !type.IsGenericType && type != typeof(string)).Distinct();

        /// <summary>Calls <see cref="JsonSerializerContextFactory.GetContext{TJsonObjectType}" /> with the given type.</summary>
        /// <exception cref="NotSupportedException">Thrown, if the factory has no serializer context for the type.</exception>
        internal static JsonSerializerContext GetContext(Type type)
        {
            try
            {
                return (JsonSerializerContext)s_getContextMethod.MakeGenericMethod(type).Invoke(null, null)!;
            }
            catch (TargetInvocationException exception) when (exception.InnerException != null)
            {
                ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
                throw;
            }
        }
    }
}
#endif
