using Microsoft.VisualStudio.TestTools.UnitTesting;
using Onspring.API.SDK.Json;
using Onspring.API.SDK.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

namespace Onspring.API.SDK.Tests.Tests.Unit.Json
{
    [TestClass, ExcludeFromCodeCoverage]
    public class AotCompatibilityTests
    {
        [TestMethod]
        public void Assembly_HasIsTrimmableMetadata()
        {
            var assembly = typeof(OnspringClient).Assembly;
            var metadata = assembly.GetCustomAttributes<AssemblyMetadataAttribute>();

            var trimAttribute = metadata.FirstOrDefault(a => a.Key == "IsTrimmable");

            Assert.IsNotNull(trimAttribute, "Expected AssemblyMetadataAttribute 'IsTrimmable' to be present (emitted by IsAotCompatible=true).");
            Assert.AreEqual("True", trimAttribute.Value);
        }

        [TestMethod]
        public void Assembly_DoesNotReferenceNewtonsoftJsonOrMicrosoftCSharp()
        {
            var assembly = typeof(OnspringClient).Assembly;
            var referencedNames = assembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

            Assert.IsFalse(referencedNames.Contains("Newtonsoft.Json"), "SDK should not reference Newtonsoft.Json.");
            Assert.IsFalse(referencedNames.Contains("Microsoft.CSharp"), "SDK should not reference Microsoft.CSharp.");
        }

        [TestMethod]
        public void OnspringJsonSerializerContext_UsesSourceGeneratedResolverOnly()
        {
            var options = OnspringJsonSerializerContext.Default.Options;

            Assert.AreSame(OnspringJsonSerializerContext.Default, options.TypeInfoResolver);
        }

        [TestMethod]
        public void OnspringJsonSerializerContext_ProvidesMetadataForAllSdkWireTypes()
        {
            var expectedTypes = new[]
            {
                typeof(App),
                typeof(GetAppsResponse),
                typeof(GetPagedAppsResponse),
                typeof(Field),
                typeof(ListField),
                typeof(ReferenceField),
                typeof(FormulaField),
                typeof(ListValue),
                typeof(GetFieldsResponse),
                typeof(GetPagedFieldsResponse),
                typeof(GetFileInfoResponse),
                typeof(CreatedWithIdResponse<int>),
                typeof(CreatedWithIdResponse<Guid>),
                typeof(SaveListItemRequest),
                typeof(SaveListItemResponse),
                typeof(ResultRecord),
                typeof(GetRecordsRequest),
                typeof(GetRecordsResponse),
                typeof(GetPagedRecordsResponse),
                typeof(QueryRecordsRequest),
                typeof(SaveRecordRequest),
                typeof(SaveRecordResponse),
                typeof(DeleteRecordsRequest),
                typeof(RecordFieldValue),
                typeof(StringFieldValue),
                typeof(IntegerFieldValue),
                typeof(DecimalFieldValue),
                typeof(DateFieldValue),
                typeof(TimeSpanFieldValue),
                typeof(GuidFieldValue),
                typeof(StringListFieldValue),
                typeof(IntegerListFieldValue),
                typeof(GuidListFieldValue),
                typeof(AttachmentListFieldValue),
                typeof(ScoringGroupListFieldValue),
                typeof(FileListFieldValue),
                typeof(AttachmentFile),
                typeof(ScoringGroup),
                typeof(TimeSpanData),
                typeof(Report),
                typeof(ReportData),
                typeof(ReportDataRow),
                typeof(GetReportsForAppResponse),
                typeof(MessageResponse),
                typeof(int[]),
                typeof(IEnumerable<int>),
            };

            foreach (var type in expectedTypes)
            {
                var typeInfo = OnspringJsonSerializerContext.Default.GetTypeInfo(type);
                Assert.IsNotNull(typeInfo, $"Expected OnspringJsonSerializerContext to contain JsonTypeInfo for '{type.FullName}'.");
            }
        }
    }
}
