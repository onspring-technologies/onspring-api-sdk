using Onspring.API.SDK.Enums;
using Onspring.API.SDK.Models;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Onspring.API.SDK.Json
{
    /// <summary>
    /// Source-generated <see cref="JsonSerializerContext"/> containing serialization metadata for all
    /// Onspring API SDK request, response, and polymorphic model types for Native AOT and trimming compatibility.
    /// </summary>
    [JsonSourceGenerationOptions(
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        Converters = new[]
        {
            typeof(FieldJsonConverter),
            typeof(RecordFieldValueJsonConverter),
            typeof(FlexibleEnumJsonConverter<DataFormat>),
            typeof(FlexibleEnumJsonConverter<FieldStatus>),
            typeof(FlexibleEnumJsonConverter<FieldType>),
            typeof(FlexibleEnumJsonConverter<FileStorageSite>),
            typeof(FlexibleEnumJsonConverter<FormulaOutputType>),
            typeof(FlexibleEnumJsonConverter<Multiplicity>),
            typeof(FlexibleEnumJsonConverter<ReportDataType>),
            typeof(FlexibleEnumJsonConverter<ResultValueType>),
            typeof(FlexibleEnumJsonConverter<TimeSpanIncrement>),
            typeof(FlexibleEnumJsonConverter<TimeSpanRecurrenceType>),
        }
    )]
    // App models
    [JsonSerializable(typeof(App))]
    [JsonSerializable(typeof(GetAppsResponse))]
    [JsonSerializable(typeof(GetPagedAppsResponse))]
    // Field models
    [JsonSerializable(typeof(Field))]
    [JsonSerializable(typeof(List<Field>), TypeInfoPropertyName = "FieldList")]
    [JsonSerializable(typeof(ListField))]
    [JsonSerializable(typeof(ReferenceField))]
    [JsonSerializable(typeof(FormulaField))]
    [JsonSerializable(typeof(ListValue))]
    [JsonSerializable(typeof(GetFieldsResponse))]
    [JsonSerializable(typeof(GetPagedFieldsResponse))]
    // File models
    [JsonSerializable(typeof(GetFileInfoResponse))]
    [JsonSerializable(typeof(CreatedWithIdResponse<int>))]
    // List models
    [JsonSerializable(typeof(SaveListItemRequest))]
    [JsonSerializable(typeof(SaveListItemResponse))]
    [JsonSerializable(typeof(CreatedWithIdResponse<Guid>))]
    // Record models & polymorphic field values
    [JsonSerializable(typeof(ResultRecord))]
    [JsonSerializable(typeof(GetRecordsRequest))]
    [JsonSerializable(typeof(GetRecordsResponse))]
    [JsonSerializable(typeof(GetPagedRecordsResponse))]
    [JsonSerializable(typeof(QueryRecordsRequest))]
    [JsonSerializable(typeof(SaveRecordRequest))]
    [JsonSerializable(typeof(SaveRecordResponse))]
    [JsonSerializable(typeof(DeleteRecordsRequest))]
    [JsonSerializable(typeof(RecordFieldValue))]
    [JsonSerializable(typeof(StringFieldValue))]
    [JsonSerializable(typeof(IntegerFieldValue))]
    [JsonSerializable(typeof(DecimalFieldValue))]
    [JsonSerializable(typeof(DateFieldValue))]
    [JsonSerializable(typeof(TimeSpanFieldValue))]
    [JsonSerializable(typeof(GuidFieldValue))]
    [JsonSerializable(typeof(StringListFieldValue))]
    [JsonSerializable(typeof(IntegerListFieldValue))]
    [JsonSerializable(typeof(GuidListFieldValue))]
    [JsonSerializable(typeof(AttachmentListFieldValue))]
    [JsonSerializable(typeof(ScoringGroupListFieldValue))]
    [JsonSerializable(typeof(FileListFieldValue))]
    [JsonSerializable(typeof(AttachmentFile))]
    [JsonSerializable(typeof(ScoringGroup))]
    [JsonSerializable(typeof(TimeSpanData))]
    // Report models
    [JsonSerializable(typeof(Report))]
    [JsonSerializable(typeof(ReportData))]
    [JsonSerializable(typeof(ReportDataRow))]
    [JsonSerializable(typeof(GetReportsForAppResponse))]
    // Error/message models
    [JsonSerializable(typeof(MessageResponse))]
    // Batch request collections & runtime value types for SaveRecordRequest.Fields (Dictionary<int, object>)
    [JsonSerializable(typeof(int[]))]
    [JsonSerializable(typeof(IEnumerable<int>))]
    [JsonSerializable(typeof(List<int>))]
    [JsonSerializable(typeof(List<string>))]
    [JsonSerializable(typeof(List<Guid>))]
    [JsonSerializable(typeof(List<AttachmentFile>))]
    [JsonSerializable(typeof(List<ScoringGroup>))]
    [JsonSerializable(typeof(string[]))]
    [JsonSerializable(typeof(Guid[]))]
    [JsonSerializable(typeof(Dictionary<int, object>))]
    [JsonSerializable(typeof(List<object>))]
    [JsonSerializable(typeof(string))]
    [JsonSerializable(typeof(int))]
    [JsonSerializable(typeof(int?))]
    [JsonSerializable(typeof(long))]
    [JsonSerializable(typeof(decimal))]
    [JsonSerializable(typeof(decimal?))]
    [JsonSerializable(typeof(double))]
    [JsonSerializable(typeof(float))]
    [JsonSerializable(typeof(bool))]
    [JsonSerializable(typeof(DateTime))]
    [JsonSerializable(typeof(DateTime?))]
    [JsonSerializable(typeof(DateTimeOffset))]
    [JsonSerializable(typeof(Guid))]
    [JsonSerializable(typeof(Guid?))]
    [JsonSerializable(typeof(JsonElement))]
    public partial class OnspringJsonSerializerContext : JsonSerializerContext
    {
    }
}
