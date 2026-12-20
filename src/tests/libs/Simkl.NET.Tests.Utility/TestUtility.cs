using System.Globalization;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace SimklNET
{
    public static class TestUtility
    {
        private static string? _location;

        public static async Task<string> GetJsonFileContentAsync(string jsonFilename)
        {
            string filepath = GetJsonFilepath(jsonFilename);
            using StreamReader reader = File.OpenText(filepath);
            return await reader.ReadToEndAsync();
        }

        public static async Task<T?> DeserializeJsonAsync<T>(string jsonFilename) where T : class
        {
            string filepath = GetJsonFilepath(jsonFilename);
            using var stream = new FileStream(filepath, FileMode.Open, FileAccess.Read);

#if NET6_0_OR_GREATER
            JsonSerializerContext jsonSerializerContext = JsonSerializerContextFactory.GetContext<T>();
            return await JsonSerializer.DeserializeAsync(stream, typeof(T), jsonSerializerContext) as T;
#else
            return await JsonSerializer.DeserializeAsync<T>(stream, Constants.Json.JsonOptions);
#endif
        }

        public static async Task<IReadOnlyList<T>?> DeserializeJsonListAsync<T>(string jsonFilename) where T : class
        {
            string filepath = GetJsonFilepath(jsonFilename);
            using var stream = new FileStream(filepath, FileMode.Open, FileAccess.Read);

#if NET6_0_OR_GREATER
            JsonSerializerContext jsonSerializerContext = JsonSerializerContextFactory.GetContext<T>();
            return await JsonSerializer.DeserializeAsync(stream, typeof(IReadOnlyList<T>), jsonSerializerContext) as IReadOnlyList<T>;
#else
            return await JsonSerializer.DeserializeAsync<IReadOnlyList<T>>(stream, Constants.Json.JsonOptions);
#endif
        }

        /// <summary>Serializes an object as the library does: with the serializer context of <typeparamref name="T" />, where there is source generation.</summary>
        public static string SerializeObject<T>(T obj) where T : class
#if NET6_0_OR_GREATER
            => JsonSerializer.Serialize(obj, typeof(T), JsonSerializerContextFactory.GetContext<T>());
#else
            => JsonSerializer.Serialize<T>(obj, Constants.Json.JsonOptions);
#endif

        /// <summary>Deserializes an object as the library does: with the serializer context of <typeparamref name="T" />, where there is source generation.</summary>
        public static T? DeserializeObject<T>(string json) where T : class
#if NET6_0_OR_GREATER
            => JsonSerializer.Deserialize(json, typeof(T), JsonSerializerContextFactory.GetContext<T>()) as T;
#else
            => JsonSerializer.Deserialize<T>(json, Constants.Json.JsonOptions);
#endif

        /// <summary>
        /// Creates options to test a converter alone, e.g. with an enum or a DateTime as the root value. They enable the reflection
        /// explicitly, because the tests run without the reflection of System.Text.Json, like a Native AOT application.
        /// </summary>
        public static JsonSerializerOptions CreateConverterOptions(JsonConverter converter)
            => new()
            {
                TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
                Converters = { converter }
            };

        /// <summary>Gets the content of a JSON file without indentation, to compare it with serialized objects.</summary>
        public static async Task<string> GetCompactJsonFileContentAsync(string jsonFilename)
        {
            string json = await GetJsonFileContentAsync(jsonFilename);
            using JsonDocument document = JsonDocument.Parse(json);
            using var stream = new MemoryStream();

            using (var writer = new Utf8JsonWriter(stream))
            {
                document.RootElement.WriteTo(writer);
            }

            return System.Text.Encoding.UTF8.GetString(stream.ToArray());
        }

        public static DateTime ParseUTCDateTime(string dateTime)
            => DateTime.Parse(dateTime, CultureInfo.InvariantCulture).ToUniversalTime();

#if NET7_0_OR_GREATER
        public static DateOnly ParseDate(string date) => DateOnly.Parse(date, CultureInfo.InvariantCulture);

        public static TimeOnly ParseTime(string time) => TimeOnly.ParseExact(time, "HH:mm", CultureInfo.InvariantCulture);
#endif

        private static string GetJsonFilepath(string jsonFilename)
            => Path.Combine(GetLocation(), "..\\..\\..\\..\\JsonData", jsonFilename);

        private static string GetLocation() => _location ??= GetExecutingAssemblyDirectory();

        private static string GetExecutingAssemblyDirectory()
        {
#if SIMKL_NET_4XX_FRAMEWORK_TARGET
            string assemblyPath = new Uri(Assembly.GetExecutingAssembly().CodeBase).LocalPath;
#else
            string assemblyPath = Assembly.GetExecutingAssembly().Location;
#endif
            return Path.GetDirectoryName(assemblyPath)
                ?? throw new InvalidOperationException($"cannot determine the directory of '{assemblyPath}'");
        }

        /// <summary>The numeric part of the informational version of the library assembly (e.g. "0.1.0.5" of "0.1.0.5+86c9ac3f25").</summary>
        public static string GetLibraryNumericVersion()
            => GetNumericVersion(typeof(SimklClient).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? string.Empty);

        /// <summary>The numeric part of a version, without prerelease suffix and build metadata (e.g. "0.1.0" of "0.1.0-alpha+abc").</summary>
        public static string GetNumericVersion(string version)
        {
            int suffixIndex = version.IndexOfAny(['-', '+']);
            return suffixIndex >= 0 ? version.Substring(0, suffixIndex) : version;
        }

        public static string BuildEncodedAuthorizeUrl(string clientID, string redirectUri, string codeChallenge, string? scope = null, string? state = null)
        {
            var uriParams = new List<KeyValuePair<string, string>>
            {
                new("response_type", "code"),
                new("client_id", clientID),
                new("redirect_uri", redirectUri),
                new("code_challenge", codeChallenge),
                new("code_challenge_method", SimklPkce.S256)
            };

            if (!string.IsNullOrEmpty(scope))
                uriParams.Add(new("scope", scope!));

            if (!string.IsNullOrEmpty(state))
                uriParams.Add(new("state", state!));

            string encodedUri = string.Join("&", uriParams.Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));
            return $"{Constants.Api.BaseAuthorizationURL}oauth2/authorize?{encodedUri}";
        }
    }
}
