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
/// A metric's usage and cost per bucket over <c>[from, to)</c>, cut at UTC boundaries, within the
/// billing periods pricing it.
/// </summary>
public sealed partial record UsageCosts
{
    /// <summary>
    /// The buckets, oldest first.
    /// </summary>
    [JsonPropertyName("buckets")]
    public required IReadOnlyList<CostBucket> Buckets { get; init; }

    /// <summary>
    /// The start, inclusive.
    /// </summary>
    [JsonPropertyName("from")]
    public required DateTimeOffset From { get; init; }

    /// <summary>
    /// How long each bucket is.
    /// </summary>
    [JsonPropertyName("granularity")]
    public required Granularity Granularity { get; init; }

    /// <summary>
    /// The metric.
    /// </summary>
    [JsonPropertyName("metric")]
    public required MetricRef Metric { get; init; }

    /// <summary>
    /// The end, exclusive.
    /// </summary>
    [JsonPropertyName("to")]
    public required DateTimeOffset To { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UsageCosts? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Buckets, other.Buckets)
        && global::Meteroid.Equality.Equal(From, other.From)
        && global::Meteroid.Equality.Equal(Granularity, other.Granularity)
        && global::Meteroid.Equality.Equal(Metric, other.Metric)
        && global::Meteroid.Equality.Equal(To, other.To)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Buckets));
        hash.Add(global::Meteroid.Equality.Hash(From));
        hash.Add(global::Meteroid.Equality.Hash(Granularity));
        hash.Add(global::Meteroid.Equality.Hash(Metric));
        hash.Add(global::Meteroid.Equality.Hash(To));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
