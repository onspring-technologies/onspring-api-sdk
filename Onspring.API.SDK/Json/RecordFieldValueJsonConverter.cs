using Onspring.API.SDK.Enums;
using Onspring.API.SDK.Models;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Onspring.API.SDK.Json
{
    internal sealed class RecordFieldValueJsonConverter : JsonConverter<RecordFieldValue>
    {
        public override RecordFieldValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (var document = JsonDocument.ParseValue(ref reader))
            {
                var root = document.RootElement;
                var valueType = JsonSerializerHelper.TryReadEnumProperty<ResultValueType>(root, "type");

                switch (valueType)
                {
                    case ResultValueType.String:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.StringFieldValue));
                    case ResultValueType.Integer:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.IntegerFieldValue));
                    case ResultValueType.Decimal:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.DecimalFieldValue));
                    case ResultValueType.Date:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.DateFieldValue));
                    case ResultValueType.TimeSpan:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.TimeSpanFieldValue));
                    case ResultValueType.Guid:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.GuidFieldValue));
                    case ResultValueType.StringList:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.StringListFieldValue));
                    case ResultValueType.IntegerList:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.IntegerListFieldValue));
                    case ResultValueType.GuidList:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.GuidListFieldValue));
                    case ResultValueType.AttachmentList:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.AttachmentListFieldValue));
                    case ResultValueType.ScoringGroupList:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.ScoringGroupListFieldValue));
                    case ResultValueType.FileList:
                        return root.Deserialize(JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.FileListFieldValue));
                    default:
                        return root.Deserialize(BaseModelJsonSerializerContext.Default.RecordFieldValue);
                }
            }
        }

        public override void Write(Utf8JsonWriter writer, RecordFieldValue value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            switch (value)
            {
                case StringFieldValue stringFieldValue:
                    JsonSerializer.Serialize(writer, stringFieldValue, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.StringFieldValue));
                    break;
                case IntegerFieldValue integerFieldValue:
                    JsonSerializer.Serialize(writer, integerFieldValue, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.IntegerFieldValue));
                    break;
                case DecimalFieldValue decimalFieldValue:
                    JsonSerializer.Serialize(writer, decimalFieldValue, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.DecimalFieldValue));
                    break;
                case DateFieldValue dateFieldValue:
                    JsonSerializer.Serialize(writer, dateFieldValue, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.DateFieldValue));
                    break;
                case TimeSpanFieldValue timeSpanFieldValue:
                    JsonSerializer.Serialize(writer, timeSpanFieldValue, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.TimeSpanFieldValue));
                    break;
                case GuidFieldValue guidFieldValue:
                    JsonSerializer.Serialize(writer, guidFieldValue, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.GuidFieldValue));
                    break;
                case StringListFieldValue stringListFieldValue:
                    JsonSerializer.Serialize(writer, stringListFieldValue, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.StringListFieldValue));
                    break;
                case IntegerListFieldValue integerListFieldValue:
                    JsonSerializer.Serialize(writer, integerListFieldValue, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.IntegerListFieldValue));
                    break;
                case GuidListFieldValue guidListFieldValue:
                    JsonSerializer.Serialize(writer, guidListFieldValue, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.GuidListFieldValue));
                    break;
                case AttachmentListFieldValue attachmentListFieldValue:
                    JsonSerializer.Serialize(writer, attachmentListFieldValue, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.AttachmentListFieldValue));
                    break;
                case ScoringGroupListFieldValue scoringGroupListFieldValue:
                    JsonSerializer.Serialize(writer, scoringGroupListFieldValue, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.ScoringGroupListFieldValue));
                    break;
                case FileListFieldValue fileListFieldValue:
                    JsonSerializer.Serialize(writer, fileListFieldValue, JsonSerializerHelper.GetTypeInfo(options, OnspringJsonSerializerContext.Default.FileListFieldValue));
                    break;
                default:
                    JsonSerializer.Serialize(writer, value, BaseModelJsonSerializerContext.Default.RecordFieldValue);
                    break;
            }
        }
    }
}
