using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>Converts an average rating, which is a number, or the string <c>"-"</c>, if the site has no rating for the title.</summary>
    internal sealed class SimklRatingValueJsonConverter : JsonConverter<float?>
    {
        public override bool HandleNull => true;

        public override float? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => reader.TokenType switch
            {
                JsonTokenType.Null => null,
                JsonTokenType.Number => reader.GetSingle(),
                JsonTokenType.String => ParseRating(reader.GetString()),
                _ => throw new JsonException($"Unexpected token {reader.TokenType} for a rating.")
            };

        /// <summary>
        /// Parses a rating sent as a string. NaN and infinity ("NaN", "Infinity" or a number out of the range of a float) are not
        /// ratings, and could not be written as JSON.
        /// </summary>
        private static float? ParseRating(string? value)
            => float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float rating)
               && !float.IsNaN(rating) && !float.IsInfinity(rating) ? rating : null;

        public override void Write(Utf8JsonWriter writer, float? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
                writer.WriteNumberValue(value.Value);
            else
                writer.WriteNullValue();
        }
    }
}
