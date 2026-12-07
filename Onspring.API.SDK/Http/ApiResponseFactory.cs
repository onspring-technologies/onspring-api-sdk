using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;
using Onspring.API.SDK.Extensions;
using Onspring.API.SDK.Json;
using Onspring.API.SDK.Models;

namespace Onspring.API.SDK.Http
{
    /// <summary>
    /// Factory used to generate <see cref="ApiResponse"/> instances.
    /// </summary>
    internal static class ApiResponseFactory
    {
        /// <summary>
        /// Generates an <see cref="ApiResponse"/> based on the <paramref name="httpResponse"/>.
        /// </summary>
        /// <param name="httpResponse"></param>
        /// <param name="jsonSerializerOptions"></param>
        /// <returns></returns>
        public static async Task<ApiResponse> GetApiResponseAsync(HttpResponseMessage httpResponse, JsonSerializerOptions jsonSerializerOptions = null)
        {
            var message = await TryGetMessageAsync(httpResponse, jsonSerializerOptions);

            var apiResponse = new ApiResponse
            {
                Message = message,
                StatusCode = httpResponse.StatusCode,
            };

            return apiResponse;
        }

        /// <summary>
        /// Generates an <see cref="ApiResponse{T}"/> based on the <paramref name="httpResponse"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="httpResponse"></param>
        /// <param name="jsonTypeInfo"></param>
        /// <param name="jsonSerializerOptions"></param>
        /// <returns></returns>
        public static async Task<ApiResponse<T>> GetApiResponseAsync<T>(
            HttpResponseMessage httpResponse,
            JsonTypeInfo<T> jsonTypeInfo,
            JsonSerializerOptions jsonSerializerOptions = null)
        {
            var message = await TryGetMessageAsync(httpResponse, jsonSerializerOptions);

            var apiResponse = new ApiResponse<T>
            {
                Message = message,
                StatusCode = httpResponse.StatusCode,
            };

            if (httpResponse.IsSuccessStatusCode)
            {
                var resolvedTypeInfo = JsonSerializerHelper.GetTypeInfo(jsonSerializerOptions, jsonTypeInfo);
                apiResponse.Value = await httpResponse.Content.ReadAsJsonAsync(resolvedTypeInfo);
            }

            return apiResponse;
        }

        /// <summary>
        /// Attempts to extract a message from the <paramref name="httpResponse"/>.
        /// </summary>
        /// <returns></returns>
        internal static async Task<string> TryGetMessageAsync(HttpResponseMessage httpResponse, JsonSerializerOptions jsonSerializerOptions = null)
        {
            var message = string.Empty;

            if (
                (httpResponse.StatusCode == HttpStatusCode.Unauthorized || httpResponse.StatusCode == HttpStatusCode.Forbidden || httpResponse.StatusCode == HttpStatusCode.NotFound) &&
                IsJsonContentType(httpResponse.Content.Headers.ContentType?.MediaType)
            )
            {
                var messageTypeInfo = JsonSerializerHelper.GetTypeInfo(jsonSerializerOptions, OnspringJsonSerializerContext.Default.MessageResponse);
                var messageResponse = await httpResponse.Content.ReadAsJsonAsync(messageTypeInfo);
                message = messageResponse?.Message;
            }
            else if (httpResponse.IsSuccessStatusCode == false)
            {
                message = await httpResponse.Content.ReadAsStringAsync();
            }

            return message ?? string.Empty;
        }

        /// <summary>
        /// Determines if the provided media type indicates JSON content.
        /// </summary>
        /// <param name="mediaType"></param>
        /// <returns></returns>
        private static bool IsJsonContentType(string mediaType)
        {
            if (string.IsNullOrEmpty(mediaType))
            {
                return false;
            }

            return mediaType.IndexOf("application/json", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
