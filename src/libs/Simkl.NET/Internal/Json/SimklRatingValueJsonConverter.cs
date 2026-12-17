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
                JsonTokenType.String => float.TryParse(reader.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out float rating) ? rating : null,
                _ => throw new JsonException($"Unexpected token {reader.TokenType} for a rating.")
            };

        public override void Write(Utf8JsonWriter writer, float? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
                writer.WriteNumberValue(value.Value);
            else
                writer.WriteNullValue();
        }
    }
}
