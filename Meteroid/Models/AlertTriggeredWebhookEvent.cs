// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>AlertTriggeredWebhookEvent</c> object.</summary>
public sealed partial record AlertTriggeredWebhookEvent
{
    /// <summary>The <c>alert_id</c> property.</summary>
    [JsonPropertyName("alert_id")]
    public required string AlertId { get; init; }

    /// <summary>
    /// The customers a signal flagged, at most 100.
    /// </summary>
    [JsonPropertyName("customer_ids")]
    public required IReadOnlyList<string> CustomerIds { get; init; }

    /// <summary>
    /// <c>monitor</c> (a metric crossing its condition) or <c>signal</c> (customers entering a segment).
    /// </summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>The <c>metric_key</c> property.</summary>
    [JsonPropertyName("metric_key")]
    public required string MetricKey { get; init; }

    /// <summary>The <c>name</c> property.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// <c>INFO</c>, <c>WARNING</c> or <c>CRITICAL</c>.
    /// </summary>
    [JsonPropertyName("severity")]
    public required string Severity { get; init; }

    /// <summary>The <c>summary</c> property.</summary>
    [JsonPropertyName("summary")]
    public required string Summary { get; init; }

    /// <summary>The <c>triggered_at</c> property.</summary>
    [JsonPropertyName("triggered_at")]
    public required DateTimeOffset TriggeredAt { get; init; }

    /// <summary>
    /// The monitor's value; absent for a signal.
    /// </summary>
    [JsonPropertyName("value")]
    public double? Value { get; init; }

    /// <summary>The <c>window_date</c> property.</summary>
    [JsonPropertyName("window_date")]
    public required DateOnly WindowDate { get; init; }

    /// <summary>The <c>id</c> property.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>The <c>timestamp</c> property.</summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>The <c>type</c> property.</summary>
    [JsonPropertyName("type")]
    public required EventType Type { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(AlertTriggeredWebhookEvent? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AlertId, other.AlertId)
        && global::Meteroid.Equality.Equal(CustomerIds, other.CustomerIds)
        && global::Meteroid.Equality.Equal(Kind, other.Kind)
        && global::Meteroid.Equality.Equal(MetricKey, other.MetricKey)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Severity, other.Severity)
        && global::Meteroid.Equality.Equal(Summary, other.Summary)
        && global::Meteroid.Equality.Equal(TriggeredAt, other.TriggeredAt)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(WindowDate, other.WindowDate)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Timestamp, other.Timestamp)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AlertId));
        hash.Add(global::Meteroid.Equality.Hash(CustomerIds));
        hash.Add(global::Meteroid.Equality.Hash(Kind));
        hash.Add(global::Meteroid.Equality.Hash(MetricKey));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Severity));
        hash.Add(global::Meteroid.Equality.Hash(Summary));
        hash.Add(global::Meteroid.Equality.Hash(TriggeredAt));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(WindowDate));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Timestamp));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
