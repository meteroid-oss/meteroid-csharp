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
/// A stretch of a metric's usage no subscription bills.
/// </summary>
public sealed partial record UnattributedMetricUsage
{
    /// <summary>
    /// The stretch's start, inclusive.
    /// </summary>
    [JsonPropertyName("from")]
    public required DateTimeOffset From { get; init; }

    /// <summary>
    /// The metric.
    /// </summary>
    [JsonPropertyName("metric")]
    public required MetricRef Metric { get; init; }

    /// <summary>
    /// The metric's name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// The usage no subscription bills, aggregated as the metric aggregates.
    /// </summary>
    [JsonPropertyName("quantity")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal Quantity { get; init; }

    /// <summary>
    /// The subscriptions for a resource pricing the metric then, none of whose resources the
    /// usage is attributed to.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public required IReadOnlyList<SubscriptionRef> Subscriptions { get; init; }

    /// <summary>
    /// The stretch's end, exclusive.
    /// </summary>
    [JsonPropertyName("to")]
    public required DateTimeOffset To { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UnattributedMetricUsage? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(From, other.From)
        && global::Meteroid.Equality.Equal(Metric, other.Metric)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Quantity, other.Quantity)
        && global::Meteroid.Equality.Equal(Subscriptions, other.Subscriptions)
        && global::Meteroid.Equality.Equal(To, other.To)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(From));
        hash.Add(global::Meteroid.Equality.Hash(Metric));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Quantity));
        hash.Add(global::Meteroid.Equality.Hash(Subscriptions));
        hash.Add(global::Meteroid.Equality.Hash(To));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
