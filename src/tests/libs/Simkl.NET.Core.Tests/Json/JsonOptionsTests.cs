#if NET6_0_OR_GREATER
using System.Reflection;
using System.Text.Json.Serialization;

namespace SimklNET.Json
{
    public sealed class JsonOptionsTests
    {
        // Without a registered converter, an enum is read from and written as its number, not as the JSON value of Simkl.
        // The models are all types of the serializer contexts, so that nested models are checked too.
        [Fact]
        public void TestEnumsOfModelsHaveRegisteredConverters()
        {
            List<Type> models = [.. JsonSerializerContextTestUtility.GetSerializableModelTypes()];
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
