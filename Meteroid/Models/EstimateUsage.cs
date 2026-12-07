// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// An event to price without ingesting it.
/// </summary>
public sealed partial record EstimateUsage
{
    /// <summary>
    /// The event code (<c>api_calls</c>): every metric of this code the subscription bills prices it.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>
    /// As ingested: what metrics filter, group and aggregate by.
    /// </summary>
    [JsonPropertyName("properties")]
    public IReadOnlyDictionary<string, EstimateUsageProperties>? Properties { get; init; }

    /// <summary>
    /// RFC 3339, within the subscription's current period; now when left out.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(EstimateUsage? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(Properties, other.Properties)
        && global::Meteroid.Equality.Equal(Timestamp, other.Timestamp)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(Properties));
        hash.Add(global::Meteroid.Equality.Hash(Timestamp));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

/// <summary>
/// The <c>properties</c> value, one of <see cref="StringValue"/>, <see cref="NumberValue"/>, <see cref="BooleanValue"/>.
/// </summary>
/// <remarks>
/// Match on the nested variant records, or assign a variant's value directly. <see cref="Unrecognized"/>
/// holds any other JSON value, as sent by a newer API version.
/// </remarks>
[JsonConverter(typeof(EstimateUsagePropertiesConverter))]
public abstract partial record EstimateUsageProperties
{
    private EstimateUsageProperties() { }

    /// <summary>A <c>string</c> value.</summary>
    /// <param name="Value">The value.</param>
    public sealed record StringValue(string Value) : EstimateUsageProperties;

    /// <summary>Wraps <paramref name="value"/> in <see cref="StringValue"/>.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator EstimateUsageProperties(string value) => new StringValue(value);

    /// <summary>The value if this is <see cref="StringValue"/>, else <c>null</c>.</summary>
    public string? AsString => this is StringValue variant ? variant.Value : default(string?);

    /// <summary>A <c>double</c> value.</summary>
    /// <param name="Value">The value.</param>
    public sealed record NumberValue(double Value) : EstimateUsageProperties;

    /// <summary>Wraps <paramref name="value"/> in <see cref="NumberValue"/>.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator EstimateUsageProperties(double value) => new NumberValue(value);

    /// <summary>The value if this is <see cref="NumberValue"/>, else <c>null</c>.</summary>
    public double? AsNumber => this is NumberValue variant ? variant.Value : default(double?);

    /// <summary>A <c>bool</c> value.</summary>
    /// <param name="Value">The value.</param>
    public sealed record BooleanValue(bool Value) : EstimateUsageProperties;

    /// <summary>Wraps <paramref name="value"/> in <see cref="BooleanValue"/>.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator EstimateUsageProperties(bool value) => new BooleanValue(value);

    /// <summary>The value if this is <see cref="BooleanValue"/>, else <c>null</c>.</summary>
    public bool? AsBoolean => this is BooleanValue variant ? variant.Value : default(bool?);

    /// <summary>A value of none of the known variants, kept as raw JSON.</summary>
    /// <param name="Raw">The JSON value.</param>
    public sealed record Unrecognized(JsonElement Raw) : EstimateUsageProperties
    {
        /// <inheritdoc/>
        public bool Equals(Unrecognized? other) => other is not null && global::Meteroid.Equality.Equal(Raw, other.Raw);

        /// <inheritdoc/>
        public override int GetHashCode() => global::Meteroid.Equality.Hash(Raw);
    }
}

internal sealed class EstimateUsagePropertiesConverter : JsonConverter<EstimateUsageProperties>
{
    public override EstimateUsageProperties Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        if (root.ValueKind == JsonValueKind.Number && root.TryGetDouble(out var number0))
        {
            return new EstimateUsageProperties.NumberValue(number0);
        }
        if (root.ValueKind is JsonValueKind.True or JsonValueKind.False)
        {
            return new EstimateUsageProperties.BooleanValue(root.GetBoolean());
        }
        if (root.ValueKind == JsonValueKind.String)
        {
            return new EstimateUsageProperties.StringValue(root.GetString()!);
        }
        return new EstimateUsageProperties.Unrecognized(root.Clone());
    }

    public override void Write(Utf8JsonWriter writer, EstimateUsageProperties value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case EstimateUsageProperties.StringValue variant:
                writer.WriteStringValue(variant.Value);
                break;
            case EstimateUsageProperties.NumberValue variant:
                writer.WriteNumberValue(variant.Value);
                break;
            case EstimateUsageProperties.BooleanValue variant:
                writer.WriteBooleanValue(variant.Value);
                break;
            case EstimateUsageProperties.Unrecognized unrecognized:
                unrecognized.Raw.WriteTo(writer);
                break;
        }
    }
}
