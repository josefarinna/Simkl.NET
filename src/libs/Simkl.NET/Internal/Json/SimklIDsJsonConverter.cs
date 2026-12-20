using System.Text.Json;
using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// Converts the IDs of an item.
    /// <para>
    /// For some anime and in the search by file, Simkl names the same IDs differently (like <c>moviedb</c> instead of <c>tmdb</c>).
    /// These names are read into the usual properties, and never written. Simkl returns only one name per ID; the usual name has priority.
    /// </para>
    /// </summary>
    internal sealed class SimklIDsJsonConverter : JsonConverter<SimklIDs>
    {
        private const string SimklName = "simkl";
        private const string SimklIDName = "simkl_id";

        private static readonly (string Name, Func<SimklIDs, string?> Get, Action<SimklIDs, string?> Set)[] s_properties =
        [
            ("slug", ids => ids.Slug, (ids, value) => ids.Slug = value),
            ("imdb", ids => ids.IMDB, (ids, value) => ids.IMDB = value),
            ("tmdb", ids => ids.TMDB, (ids, value) => ids.TMDB = value),
            ("tvdb", ids => ids.TVDB, (ids, value) => ids.TVDB = value),
            ("mal", ids => ids.MAL, (ids, value) => ids.MAL = value),
            ("anidb", ids => ids.AniDB, (ids, value) => ids.AniDB = value),
            ("anilist", ids => ids.AniList, (ids, value) => ids.AniList = value),
            ("kitsu", ids => ids.Kitsu, (ids, value) => ids.Kitsu = value),
            ("anisearch", ids => ids.AniSearch, (ids, value) => ids.AniSearch = value),
            ("animeplanet", ids => ids.AnimePlanet, (ids, value) => ids.AnimePlanet = value),
            ("livechart", ids => ids.LiveChart, (ids, value) => ids.LiveChart = value),
            ("letterboxd", ids => ids.Letterboxd, (ids, value) => ids.Letterboxd = value),
            ("netflix", ids => ids.Netflix, (ids, value) => ids.Netflix = value),
            ("hulu", ids => ids.Hulu, (ids, value) => ids.Hulu = value),
            ("crunchyroll", ids => ids.Crunchyroll, (ids, value) => ids.Crunchyroll = value),
            ("tvdbslug", ids => ids.TVDBSlug, (ids, value) => ids.TVDBSlug = value),
            ("mdlslug", ids => ids.MDLSlug, (ids, value) => ids.MDLSlug = value),
            ("traktslug", ids => ids.TraktSlug, (ids, value) => ids.TraktSlug = value),
            ("mdl", ids => ids.MDL, (ids, value) => ids.MDL = value)
        ];

        private static readonly Dictionary<string, Action<SimklIDs, string?>> s_setters = CreateSetters();

        public override SimklIDs Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject)
                throw new JsonException($"Unexpected token {reader.TokenType} for the IDs.");

            var ids = new SimklIDs();

            while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
            {
                string name = reader.GetString()!;
                reader.Read();

                if (name == SimklName)
                    ids.Simkl = ReadID(ref reader);
                else if (name == SimklIDName)
                    ids.SimklID = ReadID(ref reader);
                else if (s_setters.TryGetValue(name, out Action<SimklIDs, string?>? set) && reader.GetString() is string id)
                    set(ids, id); // A null ID is missing, and doesn't replace an ID read from another name.
                else
                    reader.Skip();
            }

            return ids;
        }

        public override void Write(Utf8JsonWriter writer, SimklIDs value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();

            if (value.Simkl.HasValue)
                writer.WriteNumber(SimklName, value.Simkl.Value);

            if (value.SimklID.HasValue)
                writer.WriteNumber(SimklIDName, value.SimklID.Value);

            foreach ((string name, Func<SimklIDs, string?> get, _) in s_properties)
            {
                if (get(value) is string id)
                    writer.WriteString(name, id);
            }

            writer.WriteEndObject();
        }

        private static uint? ReadID(ref Utf8JsonReader reader) => reader.TokenType == JsonTokenType.Null ? null : reader.GetUInt32();

        private static Dictionary<string, Action<SimklIDs, string?>> CreateSetters()
        {
            var setters = new Dictionary<string, Action<SimklIDs, string?>>
            {
                ["tmdbm"] = (ids, value) => ids.TMDB ??= value,
                ["tmdbtv"] = (ids, value) => ids.TMDB ??= value,
                ["moviedb"] = (ids, value) => ids.TMDB ??= value,
                ["tvdbm"] = (ids, value) => ids.TVDB ??= value,
                ["tvdbtv"] = (ids, value) => ids.TVDB ??= value,
                ["tvdbmslug"] = (ids, value) => ids.TVDBSlug ??= value,
                ["tvdbtvslug"] = (ids, value) => ids.TVDBSlug ??= value,
                ["traktmslug"] = (ids, value) => ids.TraktSlug ??= value,
                ["trakttvslug"] = (ids, value) => ids.TraktSlug ??= value,
                ["letterslug"] = (ids, value) => ids.Letterboxd ??= value
            };

            foreach ((string name, _, Action<SimklIDs, string?> set) in s_properties)
                setters.Add(name, set);

            return setters;
        }
    }
}
