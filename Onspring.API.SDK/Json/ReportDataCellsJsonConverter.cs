using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Onspring.API.SDK.Json
{
    /// <summary>
    /// AOT-compatible JSON converter for <see cref="Models.ReportDataRow.Cells"/> that deserializes
    /// JSON primitives to CLR primitive values and complex JSON values to <see cref="JsonElement"/>.
    /// </summary>
    internal sealed class ReportDataCellsJsonConverter : JsonConverter<List<object>>
    {
        public override List<object> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType != JsonTokenType.StartArray)
            {
                throw new JsonException($"Expected StartArray token when deserializing report cells, got {reader.TokenType}.");
            }

            var cells = new List<object>();

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndArray)
                {
                    return cells;
                }

                cells.Add(ReadCellValue(ref reader));
            }

            throw new JsonException("Unexpected end of JSON while reading report cells.");
        }

        public override void Write(Utf8JsonWriter writer, List<object> value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteStartArray();

            foreach (var cell in value)
            {
                WriteCellValue(writer, cell, options);
            }

            writer.WriteEndArray();
        }

        private static object ReadCellValue(ref Utf8JsonReader reader)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.Null:
                    return null;
                case JsonTokenType.String:
                    return reader.GetString();
                case JsonTokenType.True:
                    return true;
                case JsonTokenType.False:
                    return false;
                case JsonTokenType.Number:
                    if (reader.TryGetInt64(out var longValue))
                    {
                        return longValue;
                    }

                    if (reader.TryGetDecimal(out var decimalValue))
                    {
                        return decimalValue;
                    }

                    return reader.GetDouble();
                case JsonTokenType.StartObject:
                case JsonTokenType.StartArray:
                    using (var document = JsonDocument.ParseValue(ref reader))
                    {
                        return document.RootElement.Clone();
                    }
                default:
                    throw new JsonException($"Unsupported token type {reader.TokenType} in report cell.");
            }
        }

        private static void WriteCellValue(Utf8JsonWriter writer, object cell, JsonSerializerOptions options)
        {
            switch (cell)
            {
                case null:
                    writer.WriteNullValue();
                    break;
                case string s:
                    writer.WriteStringValue(s);
                    break;
                case bool b:
                    writer.WriteBooleanValue(b);
                    break;
                case int i:
                    writer.WriteNumberValue(i);
                    break;
                case long l:
                    writer.WriteNumberValue(l);
                    break;
                case decimal d:
                    writer.WriteNumberValue(d);
                    break;
                case double dbl:
                    writer.WriteNumberValue(dbl);
                    break;
                case float f:
                    writer.WriteNumberValue(f);
                    break;
                case DateTime dt:
                    writer.WriteStringValue(dt);
                    break;
                case DateTimeOffset dto:
                    writer.WriteStringValue(dto);
                    break;
                case Guid g:
                    writer.WriteStringValue(g);
                    break;
                case JsonElement je:
                    je.WriteTo(writer);
                    break;
                default:
                    if (options != null && options.TryGetTypeInfo(cell.GetType(), out var typeInfo))
                    {
                        JsonSerializer.Serialize(writer, cell, typeInfo);
                    }
                    else if (OnspringJsonSerializerContext.Default.GetTypeInfo(cell.GetType()) is { } defaultTypeInfo)
                    {
                        JsonSerializer.Serialize(writer, cell, defaultTypeInfo);
                    }
                    else
                    {
                        throw new NotSupportedException($"Serialization of report cell type '{cell.GetType().FullName}' is not supported without reflection.");
                    }
                    break;
            }
        }
    }
}
