using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Onspring.API.SDK.Json
{
    /// <summary>
    /// AOT-compatible JSON converter for enums that reads both string names (case-insensitive)
    /// and integer values, while writing integer values to match the Onspring API wire format.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    internal sealed class FlexibleEnumJsonConverter<TEnum> : JsonConverter<TEnum>
        where TEnum : struct, Enum
    {
        public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                var enumText = reader.GetString();

                if (Enum.TryParse<TEnum>(enumText, ignoreCase: true, out var parsedFromString))
                {
                    return parsedFromString;
                }

                throw new JsonException($"Unable to convert \"{enumText}\" to enum \"{typeof(TEnum).Name}\".");
            }

            if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var intValue))
            {
                if (Enum.TryParse<TEnum>(intValue.ToString(CultureInfo.InvariantCulture), out var parsedFromNumber))
                {
                    return parsedFromNumber;
                }
            }

            throw new JsonException($"Unexpected token {reader.TokenType} when parsing enum \"{typeof(TEnum).Name}\".");
        }

        public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
        {
            writer.WriteNumberValue(Convert.ToInt32(value, CultureInfo.InvariantCulture));
        }
    }
}
