using System.Text.Json;
using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// Converts the <c>result</c> of a watched lookup, which is <c>true</c>, <c>false</c> or the string <c>"not_found"</c>.
    /// </summary>
    internal sealed class SimklWatchedResultJsonConverter : JsonConverter<SimklWatchedResult?>
    {
        private const string NotFoundValue = "not_found";

        public override SimklWatchedResult? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => reader.TokenType switch
            {
                JsonTokenType.True => SimklWatchedResult.Watched,
                JsonTokenType.False => SimklWatchedResult.NotWatched,
                JsonTokenType.String => reader.ValueTextEquals(NotFoundValue) ? SimklWatchedResult.NotFound : SimklWatchedResult.Unspecified,
                JsonTokenType.Null => null,
                _ => throw new JsonException($"Unexpected token {reader.TokenType} for a watched result.")
            };

        public override void Write(Utf8JsonWriter writer, SimklWatchedResult? value, JsonSerializerOptions options)
        {
            switch (value)
            {
                case SimklWatchedResult.Watched:
                    writer.WriteBooleanValue(true);
                    break;
                case SimklWatchedResult.NotWatched:
                    writer.WriteBooleanValue(false);
                    break;
                case SimklWatchedResult.NotFound:
                    writer.WriteStringValue(NotFoundValue);
                    break;
                default:
                    writer.WriteNullValue();
                    break;
            }
        }

        public override bool HandleNull => true;
    }
}
