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
/// A metric to create.
/// </summary>
public sealed partial record CreateMetric
{
    /// <summary>
    /// Immutable.
    /// </summary>
    [JsonPropertyName("aggregation")]
    public required Aggregation Aggregation { get; init; }

    /// <summary>
    /// The event property aggregated; required but for a count.
    /// </summary>
    [JsonPropertyName("aggregation_key")]
    public string? AggregationKey { get; init; }

    /// <summary>
    /// For a metric of money only: <c>whole_units</c> when left out. A metric of money takes no
    /// <c>unit_conversion</c>.
    /// </summary>
    [JsonPropertyName("amounts_in")]
    public AmountsIn? AmountsIn { get; init; }

    /// <summary>
    /// The customer's own subscriptions when left out.
    /// </summary>
    [JsonPropertyName("attributed_to")]
    public AttributedTo? AttributedTo { get; init; }

    /// <summary>
    /// The event property each invoice line is broken down by, still priced on its total; refused
    /// (<c>403</c>) when usage breakdowns are not in the organization's plan.
    /// </summary>
    [JsonPropertyName("breakdown_by")]
    public string? BreakdownBy { get; init; }

    /// <summary>
    /// Unique per tenant, immutable; the event code, made unique (<c>-2</c>, <c>-3</c>…), when left out.
    /// </summary>
    [JsonPropertyName("code")]
    public string? Code { get; init; }

    /// <summary>The <c>description</c> property.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The code the usage events it reads carry, immutable; <c>code</c> when left out. Several metrics
    /// may read one. One of <c>code</c> and <c>event_code</c> is sent at least.
    /// </summary>
    [JsonPropertyName("event_code")]
    public string? EventCode { get; init; }

    /// <summary>
    /// The product family, by code or id; the default family when left out.
    /// </summary>
    [JsonPropertyName("family")]
    public string? Family { get; init; }

    /// <summary>
    /// Only the events matching every one count; all of them when empty.
    /// </summary>
    [JsonPropertyName("filters")]
    public IReadOnlyList<Filter>? Filters { get; init; }

    /// <summary>
    /// The event property whose values are billed as lines of their own, each priced alone.
    /// Immutable.
    /// </summary>
    [JsonPropertyName("group_by")]
    public string? GroupBy { get; init; }

    /// <summary>
    /// <c>quantity</c> when left out.
    /// </summary>
    [JsonPropertyName("measures")]
    public MetricMeasure? Measures { get; init; }

    /// <summary>The <c>name</c> property.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// The product it measures, by code or id.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; init; }

    /// <summary>
    /// Usage divided by a factor and rounded before it is priced; none by default.
    /// </summary>
    [JsonPropertyName("unit_conversion")]
    public UnitConversion? UnitConversion { get; init; }

    /// <summary>
    /// What several units are called (<c>tokens</c>); sent with <c>unit_singular</c>.
    /// </summary>
    [JsonPropertyName("unit_plural")]
    public string? UnitPlural { get; init; }

    /// <summary>
    /// What one unit is called (<c>token</c>); sent with <c>unit_plural</c>.
    /// </summary>
    [JsonPropertyName("unit_singular")]
    public string? UnitSingular { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateMetric? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Aggregation, other.Aggregation)
        && global::Meteroid.Equality.Equal(AggregationKey, other.AggregationKey)
        && global::Meteroid.Equality.Equal(AmountsIn, other.AmountsIn)
        && global::Meteroid.Equality.Equal(AttributedTo, other.AttributedTo)
        && global::Meteroid.Equality.Equal(BreakdownBy, other.BreakdownBy)
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(EventCode, other.EventCode)
        && global::Meteroid.Equality.Equal(Family, other.Family)
        && global::Meteroid.Equality.Equal(Filters, other.Filters)
        && global::Meteroid.Equality.Equal(GroupBy, other.GroupBy)
        && global::Meteroid.Equality.Equal(Measures, other.Measures)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Product, other.Product)
        && global::Meteroid.Equality.Equal(UnitConversion, other.UnitConversion)
        && global::Meteroid.Equality.Equal(UnitPlural, other.UnitPlural)
        && global::Meteroid.Equality.Equal(UnitSingular, other.UnitSingular)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Aggregation));
        hash.Add(global::Meteroid.Equality.Hash(AggregationKey));
        hash.Add(global::Meteroid.Equality.Hash(AmountsIn));
        hash.Add(global::Meteroid.Equality.Hash(AttributedTo));
        hash.Add(global::Meteroid.Equality.Hash(BreakdownBy));
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(EventCode));
        hash.Add(global::Meteroid.Equality.Hash(Family));
        hash.Add(global::Meteroid.Equality.Hash(Filters));
        hash.Add(global::Meteroid.Equality.Hash(GroupBy));
        hash.Add(global::Meteroid.Equality.Hash(Measures));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Product));
        hash.Add(global::Meteroid.Equality.Hash(UnitConversion));
        hash.Add(global::Meteroid.Equality.Hash(UnitPlural));
        hash.Add(global::Meteroid.Equality.Hash(UnitSingular));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
