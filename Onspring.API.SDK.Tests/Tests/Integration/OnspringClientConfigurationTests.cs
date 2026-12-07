using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Onspring.API.SDK.Tests.Tests.Integration
{
    [TestClass, ExcludeFromCodeCoverage]
    public class OnspringClientConfigurationTests
    {
        [TestMethod]
        public void ParameterlessCtor_GetAndSetParams()
        {
            string apiKey = Guid.NewGuid().ToString();
            const string baseAddress = "https://localhost";
            var jsonOptions = new JsonSerializerOptions();

            var clientConfig = new OnspringClientConfiguration
            {
                ApiKey = apiKey,
                BaseAddress = baseAddress,
                JsonSerializerOptions = jsonOptions
            };

            Assert.AreEqual(apiKey, clientConfig.ApiKey, "ApiKey was not correct");
            Assert.AreEqual(baseAddress, clientConfig.BaseAddress, "BaseAddress was not correct");
            Assert.AreSame(jsonOptions, clientConfig.JsonSerializerOptions, "JsonSerializerOptions was not correct");
        }

        [TestMethod]
        public void ParameteredCtor_GetParams()
        {
            string apiKey = Guid.NewGuid().ToString();
            const string baseAddress = "https://localhost";

            var clientConfig = new OnspringClientConfiguration(baseAddress, apiKey);

            Assert.AreEqual(apiKey, clientConfig.ApiKey, "ApiKey was not correct");
            Assert.AreEqual(baseAddress, clientConfig.BaseAddress, "BaseAddress was not correct");
        }
    }
}