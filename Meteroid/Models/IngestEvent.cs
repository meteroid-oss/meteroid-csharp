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
/// One usage event.
/// </summary>
public sealed partial record IngestEvent
{
    /// <summary>
    /// The event code (<c>api_calls</c>): every metric of this <c>event_code</c> reads the event.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>
    /// The customer: its Meteroid id, or its external id.
    /// </summary>
    [JsonPropertyName("customer")]
    public required string Customer { get; init; }

    /// <summary>
    /// 1 to 255 characters; a UUID or ULID is recommended. An event is deduplicated by its
    /// <c>event_id</c> and <c>customer</c>: the first copy received is kept, later copies are ignored.
    /// </summary>
    [JsonPropertyName("event_id")]
    public required string EventId { get; init; }

    /// <summary>
    /// What metrics filter, group and aggregate by.
    /// </summary>
    [JsonPropertyName("properties")]
    public IReadOnlyDictionary<string, IngestEventProperties>? Properties { get; init; }

    /// <summary>
    /// RFC 3339; the time it is received when left out. Between 24 hours ago and 1 hour from
    /// now, or up to 13 months ago with <c>allow_backfilling</c>.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(IngestEvent? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(EventId, other.EventId)
        && global::Meteroid.Equality.Equal(Properties, other.Properties)
        && global::Meteroid.Equality.Equal(Timestamp, other.Timestamp)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(EventId));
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
[JsonConverter(typeof(IngestEventPropertiesConverter))]
public abstract partial record IngestEventProperties
{
    private IngestEventProperties() { }

    /// <summary>A <c>string</c> value.</summary>
    /// <param name="Value">The value.</param>
    public sealed record StringValue(string Value) : IngestEventProperties;

    /// <summary>Wraps <paramref name="value"/> in <see cref="StringValue"/>.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator IngestEventProperties(string value) => new StringValue(value);

    /// <summary>The value if this is <see cref="StringValue"/>, else <c>null</c>.</summary>
    public string? AsString => this is StringValue variant ? variant.Value : default(string?);

    /// <summary>A <c>double</c> value.</summary>
    /// <param name="Value">The value.</param>
    public sealed record NumberValue(double Value) : IngestEventProperties;

    /// <summary>Wraps <paramref name="value"/> in <see cref="NumberValue"/>.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator IngestEventProperties(double value) => new NumberValue(value);

    /// <summary>The value if this is <see cref="NumberValue"/>, else <c>null</c>.</summary>
    public double? AsNumber => this is NumberValue variant ? variant.Value : default(double?);

    /// <summary>A <c>bool</c> value.</summary>
    /// <param name="Value">The value.</param>
    public sealed record BooleanValue(bool Value) : IngestEventProperties;

    /// <summary>Wraps <paramref name="value"/> in <see cref="BooleanValue"/>.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator IngestEventProperties(bool value) => new BooleanValue(value);

    /// <summary>The value if this is <see cref="BooleanValue"/>, else <c>null</c>.</summary>
    public bool? AsBoolean => this is BooleanValue variant ? variant.Value : default(bool?);

    /// <summary>A value of none of the known variants, kept as raw JSON.</summary>
    /// <param name="Raw">The JSON value.</param>
    public sealed record Unrecognized(JsonElement Raw) : IngestEventProperties
    {
        /// <inheritdoc/>
        public bool Equals(Unrecognized? other) => other is not null && global::Meteroid.Equality.Equal(Raw, other.Raw);

        /// <inheritdoc/>
        public override int GetHashCode() => global::Meteroid.Equality.Hash(Raw);
    }
}

internal sealed class IngestEventPropertiesConverter : JsonConverter<IngestEventProperties>
{
    public override IngestEventProperties Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        if (root.ValueKind == JsonValueKind.Number && root.TryGetDouble(out var number0))
        {
            return new IngestEventProperties.NumberValue(number0);
        }
        if (root.ValueKind is JsonValueKind.True or JsonValueKind.False)
        {
            return new IngestEventProperties.BooleanValue(root.GetBoolean());
        }
        if (root.ValueKind == JsonValueKind.String)
        {
            return new IngestEventProperties.StringValue(root.GetString()!);
        }
        return new IngestEventProperties.Unrecognized(root.Clone());
    }

    public override void Write(Utf8JsonWriter writer, IngestEventProperties value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case IngestEventProperties.StringValue variant:
                writer.WriteStringValue(variant.Value);
                break;
            case IngestEventProperties.NumberValue variant:
                writer.WriteNumberValue(variant.Value);
                break;
            case IngestEventProperties.BooleanValue variant:
                writer.WriteBooleanValue(variant.Value);
                break;
            case IngestEventProperties.Unrecognized unrecognized:
                unrecognized.Raw.WriteTo(writer);
                break;
        }
    }
}
