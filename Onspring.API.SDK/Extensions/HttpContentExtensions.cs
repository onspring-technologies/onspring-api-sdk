using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;

namespace Onspring.API.SDK.Extensions
{
    /// <summary>
    /// Extensions around <see cref="HttpContent"/>.
    /// </summary>
    internal static class HttpContentExtensions
    {
        /// <summary>
        /// Reads the <paramref name="content"/> content as JSON and deserializes it into an object.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="content"></param>
        /// <param name="jsonTypeInfo"></param>
        /// <returns></returns>
        public static async Task<T> ReadAsJsonAsync<T>(this HttpContent content, JsonTypeInfo<T> jsonTypeInfo)
        {
            if (content == null || content.Headers.ContentLength == 0)
            {
                return default;
            }

            using (var stream = await content.ReadAsStreamAsync())
            {
                if (stream.CanSeek && stream.Length == 0)
                {
                    return default;
                }

                return await JsonSerializer.DeserializeAsync(stream, jsonTypeInfo);
            }
        }
    }
}
