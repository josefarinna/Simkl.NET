using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// Converts the dates of the data files (trending and calendar) and of the TV and anime endpoints to UTC. They are ISO 8601 timestamps
    /// (<c>2026-12-13T05:00:00Z</c>), dates only (<c>2026-12-13</c>) or US dates (<c>12/13/2026</c>); without an offset, they are in UTC.
    /// <para>Empty or unknown values are read as <see langword="null" />. Values are written as ISO 8601 timestamps in UTC; values without a kind are UTC.</para>
    /// </summary>
    internal sealed class SimklDataDateTimeJsonConverter : JsonConverter<DateTime?>
    {
        private const DateTimeStyles UTCStyles = DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal;

        private static readonly string[] s_dateFormats = ["MM/dd/yyyy", "M/d/yyyy", "yyyy-MM-dd"];

        public override bool HandleNull => true;

        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => reader.TokenType switch
            {
                JsonTokenType.Null => null,
                JsonTokenType.String => Parse(reader.GetString()),
                _ => throw new JsonException($"Unexpected token {reader.TokenType} for a date.")
            };

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
                writer.WriteStringValue(value.Value.ToSimklUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture));
            else
                writer.WriteNullValue();
        }

        internal static DateTime? Parse(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            if (DateTime.TryParseExact(value, s_dateFormats, CultureInfo.InvariantCulture, UTCStyles, out DateTime date))
                return date;

            return DateTime.TryParse(value, CultureInfo.InvariantCulture, UTCStyles, out DateTime dateTime) ? dateTime : null;
        }
    }
}
