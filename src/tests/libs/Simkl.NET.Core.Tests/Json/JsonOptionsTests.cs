#if NET6_0_OR_GREATER
using System.Reflection;
using System.Text.Json.Serialization;

namespace SimklNET.Json
{
    public sealed class JsonOptionsTests
    {
        private static readonly MethodInfo s_getContextMethod = typeof(JsonSerializerContextFactory).GetMethod(
            nameof(JsonSerializerContextFactory.GetContext), BindingFlags.Static | BindingFlags.NonPublic)!;

        // Without a registered converter, an enum is read from and written as its number, not as the JSON value of Simkl.
        [Fact]
        public void TestEnumsOfModelsHaveRegisteredConverters()
        {
            List<Type> models = [.. typeof(SimklClient).Assembly.GetExportedTypes().Where(IsModel)];
            models.ShouldNotBeEmpty();

            string[] missingConverters =
            [
                .. models
                    .SelectMany(model => model.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                    .Where(property => property.GetCustomAttribute<JsonConverterAttribute>() == null)
                    .SelectMany(property => GetEnumTypes(property.PropertyType))
                    .Distinct()
                    .Where(enumType => !Constants.Json.JsonOptions.Converters.Any(converter => converter.CanConvert(enumType)))
                    .Select(enumType => enumType.Name)
                    .OrderBy(name => name, StringComparer.Ordinal)
            ];

            missingConverters.ShouldBeEmpty();
        }

        // A model is a type, which has a registered JSON serializer context.
        private static bool IsModel(Type type)
        {
            if (!type.IsClass || type.IsAbstract || type.IsGenericTypeDefinition)
                return false;

            try
            {
                s_getContextMethod.MakeGenericMethod(type).Invoke(null, null);
                return true;
            }
            catch (TargetInvocationException exception) when (exception.InnerException is NotSupportedException)
            {
                return false;
            }
        }

        private static IEnumerable<Type> GetEnumTypes(Type type)
        {
            Type underlyingType = Nullable.GetUnderlyingType(type) ?? type;

            if (underlyingType.IsEnum)
                return [underlyingType];

            if (underlyingType.IsArray)
                return GetEnumTypes(underlyingType.GetElementType()!);

            if (underlyingType.IsGenericType)
                return underlyingType.GetGenericArguments().SelectMany(GetEnumTypes);

            return [];
        }
    }
}
#endif
