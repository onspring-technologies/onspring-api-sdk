using Microsoft.VisualStudio.TestTools.UnitTesting;
using Onspring.API.SDK.Enums;
using Onspring.API.SDK.Extensions;
using Onspring.API.SDK.Json;
using Onspring.API.SDK.Models;
using Onspring.API.SDK.Tests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;

namespace Onspring.API.SDK.Tests.Tests.Unit.Json
{
    [TestClass, ExcludeFromCodeCoverage]
    public class OnspringJsonSerializerContextTests
    {
        [TestMethod]
        public void Field_PolymorphicDeserialization_WithCamelCaseStringEnumsAndOutOfOrderType_ReturnsExpectedSubtypes()
        {
            var listValueId = Guid.NewGuid();
            var formulaValueId = Guid.NewGuid();

            var json = $$"""
            {
                "items": [
                    {
                        "appId": 1,
                        "id": 10,
                        "name": "Text Field",
                        "status": "Enabled",
                        "isRequired": true,
                        "isUnique": false,
                        "type": "Text"
                    },
                    {
                        "appId": 1,
                        "id": 20,
                        "name": "List Field",
                        "status": "Enabled",
                        "listId": 99,
                        "multiplicity": "MultiSelect",
                        "values": [
                            {
                                "id": "{{listValueId}}",
                                "name": "Item 1",
                                "sortOrder": 1,
                                "numericValue": 10.5,
                                "color": "#ff0000"
                            }
                        ],
                        "type": "List"
                    },
                    {
                        "appId": 1,
                        "id": 30,
                        "name": "Reference Field",
                        "status": "Disabled",
                        "multiplicity": "SingleSelect",
                        "referencedAppId": 42,
                        "type": "Reference"
                    },
                    {
                        "appId": 1,
                        "id": 40,
                        "name": "Formula Field",
                        "status": "Invalid",
                        "outputType": "ListValue",
                        "values": [
                            {
                                "id": "{{formulaValueId}}",
                                "name": "Formula Item",
                                "sortOrder": 2
                            }
                        ],
                        "type": "Formula"
                    },
                    {
                        "appId": 1,
                        "id": 50,
                        "name": "Unknown Future Field",
                        "status": "Enabled",
                        "type": 9999
                    }
                ]
            }
            """;

            var response = JsonSerializer.Deserialize(json, OnspringJsonSerializerContext.Default.GetFieldsResponse);

            Assert.IsNotNull(response);
            Assert.AreEqual(5, response.Items.Count);

            Assert.AreEqual(typeof(Field), response.Items[0].GetType());
            Assert.AreEqual(FieldType.Text, response.Items[0].Type);
            Assert.AreEqual(FieldStatus.Enabled, response.Items[0].Status);
            Assert.IsTrue(response.Items[0].IsRequired);

            Assert.IsInstanceOfType<ListField>(response.Items[1]);
            var listField = (ListField)response.Items[1];
            Assert.AreEqual(99, listField.ListId);
            Assert.AreEqual(Multiplicity.MultiSelect, listField.Multiplicity);
            Assert.AreEqual(1, listField.Values.Count);
            Assert.AreEqual(listValueId, listField.Values[0].Id);
            Assert.AreEqual(10.5m, listField.Values[0].NumericValue);

            Assert.IsInstanceOfType<ReferenceField>(response.Items[2]);
            var referenceField = (ReferenceField)response.Items[2];
            Assert.AreEqual(Multiplicity.SingleSelect, referenceField.Multiplicity);
            Assert.AreEqual(42, referenceField.ReferencedAppId);
            Assert.AreEqual(FieldStatus.Disabled, referenceField.Status);

            Assert.IsInstanceOfType<FormulaField>(response.Items[3]);
            var formulaField = (FormulaField)response.Items[3];
            Assert.AreEqual(FormulaOutputType.ListValue, formulaField.OutputType);
            Assert.AreEqual(1, formulaField.Values.Count);
            Assert.AreEqual(formulaValueId, formulaField.Values[0].Id);

            Assert.AreEqual(typeof(Field), response.Items[4].GetType());
            Assert.AreEqual((FieldType)9999, response.Items[4].Type);
        }

        [TestMethod]
        public void Field_PolymorphicRoundTrip_WithNumericEnums_PreservesDerivedProperties()
        {
            var original = new GetFieldsResponse
            {
                Items = new List<Field>
                {
                    new Field { Id = 1, AppId = 2, Name = "Base", Type = FieldType.Number, Status = FieldStatus.Enabled },
                    new ListField
                    {
                        Id = 2,
                        AppId = 2,
                        Name = "List",
                        Type = FieldType.List,
                        ListId = 77,
                        Multiplicity = Multiplicity.MultiSelect,
                        Values = new List<ListValue> { new ListValue { Id = Guid.NewGuid(), Name = "One", SortOrder = 1 } }
                    },
                    new ReferenceField
                    {
                        Id = 3,
                        AppId = 2,
                        Name = "Ref",
                        Type = FieldType.Reference,
                        Multiplicity = Multiplicity.SingleSelect,
                        ReferencedAppId = 99
                    },
                    new FormulaField
                    {
                        Id = 4,
                        AppId = 2,
                        Name = "Formula",
                        Type = FieldType.Formula,
                        OutputType = FormulaOutputType.Numeric,
                        Values = new List<ListValue>()
                    },
                    null
                }
            };

            var json = JsonSerializer.Serialize(original, OnspringJsonSerializerContext.Default.GetFieldsResponse);
            var deserialized = JsonSerializer.Deserialize(json, OnspringJsonSerializerContext.Default.GetFieldsResponse);

            Assert.IsNotNull(deserialized);
            Assert.AreEqual(5, deserialized.Items.Count);
            Assert.AreEqual(typeof(Field), deserialized.Items[0].GetType());
            Assert.IsInstanceOfType<ListField>(deserialized.Items[1]);
            Assert.AreEqual(77, ((ListField)deserialized.Items[1]).ListId);
            Assert.IsInstanceOfType<ReferenceField>(deserialized.Items[2]);
            Assert.AreEqual(99, ((ReferenceField)deserialized.Items[2]).ReferencedAppId);
            Assert.IsInstanceOfType<FormulaField>(deserialized.Items[3]);
            Assert.AreEqual(FormulaOutputType.Numeric, ((FormulaField)deserialized.Items[3]).OutputType);
            Assert.IsNull(deserialized.Items[4]);
        }

        [TestMethod]
        public void RecordFieldValue_PolymorphicRoundTrip_AllTwelveSubtypesAndUnknownFallback_SucceedsWithoutReflection()
        {
            var original = TestDataFactory.GetFullyFilledOutRecord(10, 20);
            original.FieldData.Add(new RecordFieldValue { FieldId = 99, Type = (ResultValueType)999 });

            var json = JsonSerializer.Serialize(original, OnspringJsonSerializerContext.Default.ResultRecord);
            var deserialized = JsonSerializer.Deserialize(json, OnspringJsonSerializerContext.Default.ResultRecord);

            Assert.IsNotNull(deserialized);
            Assert.AreEqual(10, deserialized.AppId);
            Assert.AreEqual(20, deserialized.RecordId);
            Assert.AreEqual(13, deserialized.FieldData.Count);

            Assert.IsInstanceOfType<StringFieldValue>(deserialized.FieldData[0]);
            Assert.AreEqual("Test string value", deserialized.FieldData[0].AsString());

            Assert.IsInstanceOfType<IntegerFieldValue>(deserialized.FieldData[1]);
            Assert.AreEqual(123, deserialized.FieldData[1].AsNullableInteger());

            Assert.IsInstanceOfType<DecimalFieldValue>(deserialized.FieldData[2]);
            Assert.AreEqual(1.2m, deserialized.FieldData[2].AsNullableDecimal());

            Assert.IsInstanceOfType<DateFieldValue>(deserialized.FieldData[3]);
            Assert.IsNotNull(deserialized.FieldData[3].AsNullableDateTime());

            Assert.IsInstanceOfType<TimeSpanFieldValue>(deserialized.FieldData[4]);
            Assert.AreEqual(TimeSpanRecurrenceType.None, deserialized.FieldData[4].AsTimeSpanData().Recurrence);

            Assert.IsInstanceOfType<GuidFieldValue>(deserialized.FieldData[5]);
            Assert.IsNotNull(deserialized.FieldData[5].AsNullableGuid());

            Assert.IsInstanceOfType<StringListFieldValue>(deserialized.FieldData[6]);
            CollectionAssert.AreEqual(new List<string> { "Test StringList value" }, deserialized.FieldData[6].AsStringList());

            Assert.IsInstanceOfType<IntegerListFieldValue>(deserialized.FieldData[7]);
            CollectionAssert.AreEqual(new List<int> { 321 }, deserialized.FieldData[7].AsIntegerList());

            Assert.IsInstanceOfType<GuidListFieldValue>(deserialized.FieldData[8]);
            Assert.AreEqual(1, deserialized.FieldData[8].AsGuidList().Count);

            Assert.IsInstanceOfType<AttachmentListFieldValue>(deserialized.FieldData[9]);
            Assert.AreEqual(1, deserialized.FieldData[9].AsAttachmentList().Count);

            Assert.IsInstanceOfType<ScoringGroupListFieldValue>(deserialized.FieldData[10]);
            Assert.AreEqual(1, deserialized.FieldData[10].AsScoringGroupList().Count);

            Assert.IsInstanceOfType<FileListFieldValue>(deserialized.FieldData[11]);
            CollectionAssert.AreEqual(new List<int> { 333 }, deserialized.FieldData[11].AsFileList());

            Assert.AreEqual(typeof(RecordFieldValue), deserialized.FieldData[12].GetType());
            Assert.AreEqual(99, deserialized.FieldData[12].FieldId);
            Assert.AreEqual((ResultValueType)999, deserialized.FieldData[12].Type);
        }

        [TestMethod]
        public void RecordFieldValue_Deserialization_WithStringEnumsAndOutOfOrderType_Succeeds()
        {
            var guid = Guid.NewGuid();
            var json = $$"""
            {
                "appId": 5,
                "recordId": 100,
                "fieldData": [
                    { "fieldId": 1, "value": "hello", "type": "String" },
                    { "fieldId": 2, "value": "42", "type": "Integer" },
                    { "fieldId": 3, "value": null, "type": "Decimal" },
                    { "fieldId": 4, "value": "{{guid}}", "type": "Guid" }
                ]
            }
            """;

            var record = JsonSerializer.Deserialize(json, OnspringJsonSerializerContext.Default.ResultRecord);

            Assert.IsNotNull(record);
            Assert.AreEqual("hello", record.FieldData[0].AsString());
            Assert.AreEqual(42, record.FieldData[1].AsNullableInteger());
            Assert.IsNull(record.FieldData[2].AsNullableDecimal());
            Assert.AreEqual(guid, record.FieldData[3].AsNullableGuid());
        }

        [TestMethod]
        public void SaveRecordRequest_Serialization_WithAllFieldValueTypesAndExtraPrimitives_SucceedsWithoutReflection()
        {
            var record = TestDataFactory.GetFullyFilledOutRecord(5, 10);
            var saveRequest = record.ToSaveRequest();
            saveRequest.Fields[100] = null;
            saveRequest.Fields[101] = true;
            saveRequest.Fields[102] = 9876543210L;
            saveRequest.Fields[103] = 3.14d;
            saveRequest.Fields[104] = DateTimeOffset.UtcNow;
            saveRequest.Fields[105] = new[] { 1, 2, 3 };
            saveRequest.Fields[106] = new[] { "a", "b" };
            saveRequest.Fields[107] = new[] { Guid.NewGuid() };

            var json = JsonSerializer.Serialize(saveRequest, OnspringJsonSerializerContext.Default.SaveRecordRequest);

            Assert.IsFalse(string.IsNullOrWhiteSpace(json));
            using var doc = JsonDocument.Parse(json);
            var fields = doc.RootElement.GetProperty("Fields");
            Assert.AreEqual("Test string value", fields.GetProperty("1").GetString());
            Assert.AreEqual(123, fields.GetProperty("2").GetInt32());
            Assert.AreEqual(1.2m, fields.GetProperty("3").GetDecimal());
            Assert.AreEqual(JsonValueKind.Null, fields.GetProperty("100").ValueKind);
            Assert.IsTrue(fields.GetProperty("101").GetBoolean());
            Assert.AreEqual(9876543210L, fields.GetProperty("102").GetInt64());
        }

        [TestMethod]
        public void SaveListItemRequest_Serialization_IgnoresListId()
        {
            var id = Guid.NewGuid();
            var request = new SaveListItemRequest
            {
                ListId = 42,
                Id = id,
                Name = "Active",
                NumericValue = 1.5m,
                Color = "#00ff00",
                Weight = 3
            };

            var json = JsonSerializer.Serialize(request, OnspringJsonSerializerContext.Default.SaveListItemRequest);

            using var doc = JsonDocument.Parse(json);
            Assert.IsFalse(doc.RootElement.TryGetProperty("ListId", out _));
            Assert.IsFalse(doc.RootElement.TryGetProperty("listId", out _));
            Assert.AreEqual(id, doc.RootElement.GetProperty("Id").GetGuid());
            Assert.AreEqual("Active", doc.RootElement.GetProperty("Name").GetString());
            Assert.AreEqual(1.5m, doc.RootElement.GetProperty("NumericValue").GetDecimal());
            Assert.AreEqual("#00ff00", doc.RootElement.GetProperty("Color").GetString());
            Assert.AreEqual(3, doc.RootElement.GetProperty("Weight").GetInt32());
        }

        [TestMethod]
        public void SaveListItemResponse_Deserialization_SucceedsWithoutReflection()
        {
            var id = Guid.NewGuid();
            var json = $$"""{"id":"{{id}}"}""";

            var response = JsonSerializer.Deserialize(json, OnspringJsonSerializerContext.Default.SaveListItemResponse);

            Assert.IsNotNull(response);
            Assert.AreEqual(id, response.Id);
        }

        [TestMethod]
        public void ReportData_DeserializationAndSerialization_HandlesMixedPrimitiveAndComplexCells()
        {
            var json = """
            {
                "columns": ["Text", "Int", "Decimal", "Bool", "Null", "Obj", "Arr"],
                "rows": [
                    {
                        "recordId": 7,
                        "cells": ["abc", 42, 12.34, true, null, {"k":"v"}, [1, 2]]
                    },
                    {
                        "recordId": 8,
                        "cells": null
                    }
                ]
            }
            """;

            var reportData = JsonSerializer.Deserialize(json, OnspringJsonSerializerContext.Default.ReportData);

            Assert.IsNotNull(reportData);
            Assert.AreEqual(2, reportData.Rows.Count);

            var cells = reportData.Rows[0].Cells;
            Assert.AreEqual("abc", cells[0]);
            Assert.AreEqual(42L, cells[1]);
            Assert.AreEqual(12.34m, cells[2]);
            Assert.AreEqual(true, cells[3]);
            Assert.IsNull(cells[4]);
            Assert.IsInstanceOfType<JsonElement>(cells[5]);
            Assert.AreEqual("v", ((JsonElement)cells[5]).GetProperty("k").GetString());
            Assert.IsInstanceOfType<JsonElement>(cells[6]);
            Assert.AreEqual(2, ((JsonElement)cells[6]).GetArrayLength());
            Assert.IsNull(reportData.Rows[1].Cells);

            var roundTrippedJson = JsonSerializer.Serialize(reportData, OnspringJsonSerializerContext.Default.ReportData);
            var roundTripped = JsonSerializer.Deserialize(roundTrippedJson, OnspringJsonSerializerContext.Default.ReportData);

            Assert.IsNotNull(roundTripped);
            Assert.AreEqual("abc", roundTripped.Rows[0].Cells[0]);
            Assert.AreEqual(42L, roundTripped.Rows[0].Cells[1]);
            Assert.AreEqual(12.34m, roundTripped.Rows[0].Cells[2]);
            Assert.AreEqual(true, roundTripped.Rows[0].Cells[3]);
            Assert.IsNull(roundTripped.Rows[0].Cells[4]);
            Assert.AreEqual("v", ((JsonElement)roundTripped.Rows[0].Cells[5]).GetProperty("k").GetString());
            Assert.IsNull(roundTripped.Rows[1].Cells);
        }

        [TestMethod]
        public void ReportData_Deserialization_WithInvalidCellsToken_ThrowsJsonException()
        {
            var json = """{"columns":[],"rows":[{"recordId":1,"cells":"not-an-array"}]}""";

            Assert.ThrowsExactly<JsonException>(() =>
                JsonSerializer.Deserialize(json, OnspringJsonSerializerContext.Default.ReportData));
        }

        [TestMethod]
        public void QueryRecordsRequest_Serialization_WritesEnumAsInteger()
        {
            var request = new QueryRecordsRequest
            {
                AppId = 1,
                Filter = "1 eq 'test'",
                FieldIds = new List<int> { 1, 2 },
                DataFormat = DataFormat.Formatted
            };

            var json = JsonSerializer.Serialize(request, OnspringJsonSerializerContext.Default.QueryRecordsRequest);

            using var doc = JsonDocument.Parse(json);
            Assert.AreEqual(JsonValueKind.Number, doc.RootElement.GetProperty("DataFormat").ValueKind);
            Assert.AreEqual((int)DataFormat.Formatted, doc.RootElement.GetProperty("DataFormat").GetInt32());
        }

        [TestMethod]
        public void FlexibleEnumJsonConverter_WithInvalidEnumString_ThrowsJsonException()
        {
            var json = """{"appId":1,"dataFormat":"NotAValidFormat"}""";

            Assert.ThrowsExactly<JsonException>(() =>
                JsonSerializer.Deserialize(json, OnspringJsonSerializerContext.Default.QueryRecordsRequest));
        }

        [TestMethod]
        public void FlexibleEnumJsonConverter_WithCaseInsensitiveStringAndNumericString_DeserializesCorrectly()
        {
            var jsonFromLower = """{"appId":1,"dataFormat":"formatted"}""";
            var jsonFromNumericString = """{"appId":1,"dataFormat":"1"}""";

            var fromLower = JsonSerializer.Deserialize(jsonFromLower, OnspringJsonSerializerContext.Default.QueryRecordsRequest);
            var fromNumericString = JsonSerializer.Deserialize(jsonFromNumericString, OnspringJsonSerializerContext.Default.QueryRecordsRequest);

            Assert.AreEqual(DataFormat.Formatted, fromLower.DataFormat);
            Assert.AreEqual(DataFormat.Formatted, fromNumericString.DataFormat);
        }

        [TestMethod]
        public void BatchIntEnumerable_Serialization_WorksWithLazyLinqIterator()
        {
            IEnumerable<int> lazyIds = Enumerable.Range(1, 3).Where(i => i > 0);

            var json = JsonSerializer.Serialize(lazyIds, OnspringJsonSerializerContext.Default.IEnumerableInt32);

            Assert.AreEqual("[1,2,3]", json);
        }
    }
}
