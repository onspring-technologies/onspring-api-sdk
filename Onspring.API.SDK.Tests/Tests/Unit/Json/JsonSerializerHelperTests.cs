using Microsoft.VisualStudio.TestTools.UnitTesting;
using Onspring.API.SDK.Enums;
using Onspring.API.SDK.Extensions;
using Onspring.API.SDK.Http;
using Onspring.API.SDK.Json;
using Onspring.API.SDK.Models;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Onspring.API.SDK.Tests.Tests.Unit.Json
{
    [TestClass, ExcludeFromCodeCoverage]
    public class JsonSerializerHelperTests
    {
        [TestMethod]
        public void GetTypeInfo_WhenOptionsIsNull_ReturnsDefaultTypeInfo()
        {
            var typeInfo = JsonSerializerHelper.GetTypeInfo(null, OnspringJsonSerializerContext.Default.App);

            Assert.AreSame(OnspringJsonSerializerContext.Default.App, typeInfo);
        }

        [TestMethod]
        public void GetTypeInfo_WhenCustomOptionsWithoutTypeInfoResolver_UsesSourceGeneratedContextWithCustomSettings()
        {
            var customOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true,
            };

            var typeInfo = JsonSerializerHelper.GetTypeInfo(customOptions, OnspringJsonSerializerContext.Default.App);
            var json = JsonSerializer.Serialize(new App { Id = 1, Name = "Demo", Href = "/apps/1" }, typeInfo);

            using var doc = JsonDocument.Parse(json);
            Assert.AreEqual(1, doc.RootElement.GetProperty("id").GetInt32());
            Assert.AreEqual("Demo", doc.RootElement.GetProperty("name").GetString());

            // Calling again with the same options instance hits the cached context.
            var cachedTypeInfo = JsonSerializerHelper.GetTypeInfo(customOptions, OnspringJsonSerializerContext.Default.App);
            Assert.AreSame(typeInfo, cachedTypeInfo);
        }

        [TestMethod]
        public void GetTypeInfo_WhenCustomOptionsWithoutTypeInfoResolver_StillSupportsPolymorphicFields()
        {
            var customOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            var typeInfo = JsonSerializerHelper.GetTypeInfo(customOptions, OnspringJsonSerializerContext.Default.Field);
            var json = """{"id":5,"appId":1,"name":"Ref","type":"Reference","referencedAppId":12,"multiplicity":"SingleSelect"}""";

            var field = JsonSerializer.Deserialize(json, typeInfo);

            Assert.IsInstanceOfType<ReferenceField>(field);
            Assert.AreEqual(12, ((ReferenceField)field).ReferencedAppId);
            Assert.AreEqual(Multiplicity.SingleSelect, ((ReferenceField)field).Multiplicity);
        }

        [TestMethod]
        public void GetTypeInfo_WhenCustomOptionsHasExplicitTypeInfoResolver_ResolvesFromProvidedResolver()
        {
            var customOptions = new JsonSerializerOptions
            {
                TypeInfoResolver = OnspringJsonSerializerContext.Default,
            };

            var typeInfo = JsonSerializerHelper.GetTypeInfo(customOptions, OnspringJsonSerializerContext.Default.App);

            Assert.IsNotNull(typeInfo);
            Assert.IsTrue(customOptions.IsReadOnly);
        }

        [TestMethod]
        public async Task ReadAsJsonAsync_WhenContentIsEmpty_ReturnsDefaultWithoutThrowing()
        {
            using var content = new StringContent(string.Empty, Encoding.UTF8, "application/json");

            var result = await content.ReadAsJsonAsync(OnspringJsonSerializerContext.Default.App);

            Assert.IsNull(result);
        }

        [TestMethod]
        public async Task ReadAsJsonAsync_WhenContentIsNull_ReturnsDefaultWithoutThrowing()
        {
            HttpContent content = null;

            var result = await content.ReadAsJsonAsync(OnspringJsonSerializerContext.Default.App);

            Assert.IsNull(result);
        }

        [TestMethod]
        public async Task ApiResponseFactory_WithEmptyJsonUnauthorizedResponse_ReturnsEmptyMessageWithoutThrowing()
        {
            using var response = new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                Content = new StringContent(string.Empty, Encoding.UTF8, "application/json")
            };

            var apiResponse = await ApiResponseFactory.GetApiResponseAsync(response);

            Assert.AreEqual(HttpStatusCode.Unauthorized, apiResponse.StatusCode);
            Assert.AreEqual(string.Empty, apiResponse.Message);
        }

        [TestMethod]
        public async Task ApiResponseFactory_WithJsonUnauthorizedMessageResponse_ExtractsMessage()
        {
            using var response = new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                Content = new StringContent("""{"message":"Invalid API key"}""", Encoding.UTF8, "application/json")
            };

            var apiResponse = await ApiResponseFactory.GetApiResponseAsync(response);

            Assert.AreEqual(HttpStatusCode.Unauthorized, apiResponse.StatusCode);
            Assert.AreEqual("Invalid API key", apiResponse.Message);
        }
    }
}
