using System.Text.Json;
using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>Converts a <see cref="SimklNumberRange" />, which is a number, like <c>12</c>, or an array of the first and last number, like <c>[9, 11]</c>.</summary>
    internal sealed class SimklNumberRangeJsonConverter : JsonConverter<SimklNumberRange>
    {
        public override SimklNumberRange? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Number)
                return new SimklNumberRange(reader.GetUInt32());

            if (reader.TokenType != JsonTokenType.StartArray)
                throw new JsonException($"Unexpected token {reader.TokenType} for a number range.");

            uint first = ReadNumber(ref reader);
            uint last = ReadNumber(ref reader);

            if (!reader.Read() || reader.TokenType != JsonTokenType.EndArray)
                throw new JsonException("A number range must have two numbers.");

            return new SimklNumberRange(first, last);
        }

        public override void Write(Utf8JsonWriter writer, SimklNumberRange value, JsonSerializerOptions options)
        {
            if (value.IsSingleNumber)
            {
                writer.WriteNumberValue(value.First);
                return;
            }

            writer.WriteStartArray();
            writer.WriteNumberValue(value.First);
            writer.WriteNumberValue(value.Last);
            writer.WriteEndArray();
        }

        private static uint ReadNumber(ref Utf8JsonReader reader)
        {
            if (!reader.Read() || reader.TokenType != JsonTokenType.Number)
                throw new JsonException("A number range must have two numbers.");

            return reader.GetUInt32();
        }
    }
}
