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
/// Usage by metric over <c>[from, to)</c>.
/// </summary>
public sealed partial record UsageReport
{
    /// <summary>
    /// On a subscription's current period only: when the reading, quantities included, was
    /// computed; it is shared for up to 30 seconds.
    /// </summary>
    [JsonPropertyName("computed_at")]
    public DateTimeOffset? ComputedAt { get; init; }

    /// <summary>
    /// The start, inclusive.
    /// </summary>
    [JsonPropertyName("from")]
    public required DateTimeOffset From { get; init; }

    /// <summary>
    /// The usage of each metric.
    /// </summary>
    [JsonPropertyName("metrics")]
    public required IReadOnlyList<MetricUsage> Metrics { get; init; }

    /// <summary>
    /// Beta: the metrics' projected costs added up; absent unless every metric has one.
    /// </summary>
    [JsonPropertyName("projected_totals")]
    public IReadOnlyList<UsageAmount>? ProjectedTotals { get; init; }

    /// <summary>
    /// The end, exclusive.
    /// </summary>
    [JsonPropertyName("to")]
    public required DateTimeOffset To { get; init; }

    /// <summary>
    /// Beta: the metrics' costs added up, per currency or credit unit.
    /// </summary>
    [JsonPropertyName("totals")]
    public IReadOnlyList<UsageAmount>? Totals { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UsageReport? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ComputedAt, other.ComputedAt)
        && global::Meteroid.Equality.Equal(From, other.From)
        && global::Meteroid.Equality.Equal(Metrics, other.Metrics)
        && global::Meteroid.Equality.Equal(ProjectedTotals, other.ProjectedTotals)
        && global::Meteroid.Equality.Equal(To, other.To)
        && global::Meteroid.Equality.Equal(Totals, other.Totals)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ComputedAt));
        hash.Add(global::Meteroid.Equality.Hash(From));
        hash.Add(global::Meteroid.Equality.Hash(Metrics));
        hash.Add(global::Meteroid.Equality.Hash(ProjectedTotals));
        hash.Add(global::Meteroid.Equality.Hash(To));
        hash.Add(global::Meteroid.Equality.Hash(Totals));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
