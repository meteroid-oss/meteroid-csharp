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
/// What an event would add to the subscription's next invoice, were it ingested now.
/// </summary>
public sealed partial record UsageEstimate
{
    /// <summary>
    /// False when a metric's fee could not be estimated: <c>totals</c> then leaves it out.
    /// </summary>
    [JsonPropertyName("complete")]
    public required bool Complete { get; init; }

    /// <summary>
    /// When the usage it adds to was read.
    /// </summary>
    [JsonPropertyName("computed_at")]
    public required DateTimeOffset ComputedAt { get; init; }

    /// <summary>
    /// The metrics that would bill it; empty when none would: filtered out, outside the
    /// subscription's scope, or nothing invoiced (a subscription cancelled or paused). Empty means
    /// "not billed", not "free".
    /// </summary>
    [JsonPropertyName("metrics")]
    public required IReadOnlyList<MetricFeeEstimate> Metrics { get; init; }

    /// <summary>
    /// The time the event is priced at.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// The metrics' fees added up, per currency or credit unit.
    /// </summary>
    [JsonPropertyName("totals")]
    public required IReadOnlyList<EventCost> Totals { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UsageEstimate? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Complete, other.Complete)
        && global::Meteroid.Equality.Equal(ComputedAt, other.ComputedAt)
        && global::Meteroid.Equality.Equal(Metrics, other.Metrics)
        && global::Meteroid.Equality.Equal(Timestamp, other.Timestamp)
        && global::Meteroid.Equality.Equal(Totals, other.Totals)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Complete));
        hash.Add(global::Meteroid.Equality.Hash(ComputedAt));
        hash.Add(global::Meteroid.Equality.Hash(Metrics));
        hash.Add(global::Meteroid.Equality.Hash(Timestamp));
        hash.Add(global::Meteroid.Equality.Hash(Totals));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
