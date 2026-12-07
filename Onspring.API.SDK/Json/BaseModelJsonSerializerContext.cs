using Onspring.API.SDK.Enums;
using Onspring.API.SDK.Models;
using System.Text.Json.Serialization;

namespace Onspring.API.SDK.Json
{
    /// <summary>
    /// Internal source-generated context for base polymorphic models (<see cref="Field"/> and <see cref="RecordFieldValue"/>)
    /// without polymorphic converters registered, preventing infinite recursion when deserializing or serializing base instances.
    /// </summary>
    [JsonSourceGenerationOptions(
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        Converters = new[]
        {
            typeof(FlexibleEnumJsonConverter<FieldStatus>),
            typeof(FlexibleEnumJsonConverter<FieldType>),
            typeof(FlexibleEnumJsonConverter<ResultValueType>),
        }
    )]
    [JsonSerializable(typeof(Field))]
    [JsonSerializable(typeof(RecordFieldValue))]
    internal partial class BaseModelJsonSerializerContext : JsonSerializerContext
    {
    }
}
