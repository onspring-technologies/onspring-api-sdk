using Onspring.API.SDK.Enums;
using Onspring.API.SDK.Models;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Onspring.API.SDK.Json
{
    internal sealed class FieldJsonConverter : JsonConverter<Field>
    {
        public override Field Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (var document = JsonDocument.ParseValue(ref reader))
            {
                var root = document.RootElement;
                var fieldType = JsonSerializerHelper.TryReadEnumProperty<FieldType>(root, "type");

                switch (fieldType)
                {
                    case FieldType.List:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.ListField));
                    case FieldType.Reference:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.ReferenceField));
                    case FieldType.Formula:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.FormulaField));
                    default:
                        return root.Deserialize(BaseModelJsonSerializerContext.Default.Field);
                }
            }
        }

        public override void Write(Utf8JsonWriter writer, Field value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            switch (value)
            {
                case ListField listField:
                    JsonSerializer.Serialize(writer, listField, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.ListField));
                    break;
                case ReferenceField referenceField:
                    JsonSerializer.Serialize(writer, referenceField, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.ReferenceField));
                    break;
                case FormulaField formulaField:
                    JsonSerializer.Serialize(writer, formulaField, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.FormulaField));
                    break;
                default:
                    JsonSerializer.Serialize(writer, value, BaseModelJsonSerializerContext.Default.Field);
                    break;
            }
        }
    }
}
