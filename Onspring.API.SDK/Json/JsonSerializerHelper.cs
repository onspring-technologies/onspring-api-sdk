using Onspring.API.SDK.Enums;
using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Onspring.API.SDK.Json
{
    /// <summary>
    /// Helper for resolving source-generated <see cref="JsonTypeInfo{T}"/> instances in a Native AOT-safe manner.
    /// </summary>
    internal static class JsonSerializerHelper
    {
        private static readonly ConditionalWeakTable<JsonSerializerOptions, OnspringJsonSerializerContext> _customContexts =
            new ConditionalWeakTable<JsonSerializerOptions, OnspringJsonSerializerContext>();

        /// <summary>
        /// Resolves a <see cref="JsonTypeInfo{T}"/> using <paramref name="options"/> if provided,
        /// or returns <paramref name="defaultTypeInfo"/> from <see cref="OnspringJsonSerializerContext.Default"/>.
        /// </summary>
        public static JsonTypeInfo<T> GetTypeInfo<T>(JsonSerializerOptions options, JsonTypeInfo<T> defaultTypeInfo)
        {
            if (options == null)
            {
                return defaultTypeInfo;
            }

            if (options.TypeInfoResolver != null)
            {
                if (!options.IsReadOnly)
                {
                    options.MakeReadOnly();
                }

                if (options.TryGetTypeInfo(typeof(T), out var resolvedTypeInfo) && resolvedTypeInfo is JsonTypeInfo<T> typedInfo)
                {
                    return typedInfo;
                }
            }

            var context = _customContexts.GetValue(options, CreateContextForOptions);
            return (JsonTypeInfo<T>)context.GetTypeInfo(typeof(T));
        }

        /// <summary>
        /// Attempts to read an enum property from a <see cref="JsonElement"/> object by case-insensitive property name,
        /// accepting both string names and integer values.
        /// </summary>
        public static TEnum TryReadEnumProperty<TEnum>(JsonElement root, string propertyName)
            where TEnum : struct, Enum
        {
            if (root.ValueKind != JsonValueKind.Object)
            {
                return default;
            }

            foreach (var property in root.EnumerateObject())
            {
                if (!string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (property.Value.ValueKind == JsonValueKind.String)
                {
                    if (Enum.TryParse<TEnum>(property.Value.GetString(), ignoreCase: true, out var parsedFromString))
                    {
                        return parsedFromString;
                    }
                }
                else if (property.Value.ValueKind == JsonValueKind.Number && property.Value.TryGetInt32(out var intValue))
                {
                    if (Enum.TryParse<TEnum>(intValue.ToString(CultureInfo.InvariantCulture), out var parsedFromNumber))
                    {
                        return parsedFromNumber;
                    }
                }

                return default;
            }

            return default;
        }

        private static OnspringJsonSerializerContext CreateContextForOptions(JsonSerializerOptions sourceOptions)
        {
            var effectiveOptions = new JsonSerializerOptions(sourceOptions)
            {
                TypeInfoResolver = null,
            };

            EnsureConverter<FieldJsonConverter>(effectiveOptions, () => new FieldJsonConverter());
            EnsureConverter<RecordFieldValueJsonConverter>(effectiveOptions, () => new RecordFieldValueJsonConverter());
            EnsureConverter<FlexibleEnumJsonConverter<DataFormat>>(effectiveOptions, () => new FlexibleEnumJsonConverter<DataFormat>());
            EnsureConverter<FlexibleEnumJsonConverter<FieldStatus>>(effectiveOptions, () => new FlexibleEnumJsonConverter<FieldStatus>());
            EnsureConverter<FlexibleEnumJsonConverter<FieldType>>(effectiveOptions, () => new FlexibleEnumJsonConverter<FieldType>());
            EnsureConverter<FlexibleEnumJsonConverter<FileStorageSite>>(effectiveOptions, () => new FlexibleEnumJsonConverter<FileStorageSite>());
            EnsureConverter<FlexibleEnumJsonConverter<FormulaOutputType>>(effectiveOptions, () => new FlexibleEnumJsonConverter<FormulaOutputType>());
            EnsureConverter<FlexibleEnumJsonConverter<Multiplicity>>(effectiveOptions, () => new FlexibleEnumJsonConverter<Multiplicity>());
            EnsureConverter<FlexibleEnumJsonConverter<ReportDataType>>(effectiveOptions, () => new FlexibleEnumJsonConverter<ReportDataType>());
            EnsureConverter<FlexibleEnumJsonConverter<ResultValueType>>(effectiveOptions, () => new FlexibleEnumJsonConverter<ResultValueType>());
            EnsureConverter<FlexibleEnumJsonConverter<TimeSpanIncrement>>(effectiveOptions, () => new FlexibleEnumJsonConverter<TimeSpanIncrement>());
            EnsureConverter<FlexibleEnumJsonConverter<TimeSpanRecurrenceType>>(effectiveOptions, () => new FlexibleEnumJsonConverter<TimeSpanRecurrenceType>());

            return new OnspringJsonSerializerContext(effectiveOptions);
        }

        private static void EnsureConverter<TConverter>(JsonSerializerOptions options, Func<TConverter> factory)
            where TConverter : JsonConverter
        {
            foreach (var existing in options.Converters)
            {
                if (existing is TConverter)
                {
                    return;
                }
            }

            options.Converters.Add(factory());
        }
    }
}
