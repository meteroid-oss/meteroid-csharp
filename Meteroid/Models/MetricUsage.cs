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
/// One metric's usage over the report's range.
/// </summary>
public sealed partial record MetricUsage
{
    /// <summary>
    /// Beta, on a subscription's current period only: what the usage adds so far to its next
    /// invoice, before discounts and credits; empty while it bills nothing (a free trial).
    /// </summary>
    [JsonPropertyName("costs")]
    public IReadOnlyList<UsageAmount>? Costs { get; init; }

    /// <summary>
    /// The usage by the values of the metric's dimensions.
    /// </summary>
    [JsonPropertyName("groups")]
    public required IReadOnlyList<UsageGroup> Groups { get; init; }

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
    /// Beta: what <c>costs</c> would reach at that pace, each usage window priced whole as its invoice
    /// prices it (tiers and volumes included). Usage priced in credit counts its credits: the
    /// money billed once the wallet runs out is not projected.
    /// </summary>
    [JsonPropertyName("projected_costs")]
    public IReadOnlyList<UsageAmount>? ProjectedCosts { get; init; }

    /// <summary>
    /// Beta, on a subscription's current period only: <c>quantity</c> at its pace so far, at the
    /// period's end. Sums and counts grow linearly; max, latest, mean and unique counts stay as
    /// they are. Absent until an hour and 5% of every usage window have elapsed.
    /// </summary>
    [JsonPropertyName("projected_quantity")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? ProjectedQuantity { get; init; }

    /// <summary>
    /// The usage, aggregated as the metric aggregates.
    /// </summary>
    [JsonPropertyName("quantity")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal Quantity { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(MetricUsage? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Costs, other.Costs)
        && global::Meteroid.Equality.Equal(Groups, other.Groups)
        && global::Meteroid.Equality.Equal(Metric, other.Metric)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(ProjectedCosts, other.ProjectedCosts)
        && global::Meteroid.Equality.Equal(ProjectedQuantity, other.ProjectedQuantity)
        && global::Meteroid.Equality.Equal(Quantity, other.Quantity)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Costs));
        hash.Add(global::Meteroid.Equality.Hash(Groups));
        hash.Add(global::Meteroid.Equality.Hash(Metric));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(ProjectedCosts));
        hash.Add(global::Meteroid.Equality.Hash(ProjectedQuantity));
        hash.Add(global::Meteroid.Equality.Hash(Quantity));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
