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
/// A feature's usage reached a percentage of its limit (<c>entitlement.usage_threshold_reached</c>),
/// or the limit itself (<c>entitlement.limit_reached</c>).
/// </summary>
public sealed partial record EntitlementAlertEventData
{
    /// <summary>The <c>as_of</c> property.</summary>
    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// Always false: usage is aggregated asynchronously.
    /// </summary>
    [JsonPropertyName("exact")]
    public required bool Exact { get; init; }

    /// <summary>The <c>feature</c> property.</summary>
    [JsonPropertyName("feature")]
    public required FeatureRef Feature { get; init; }

    /// <summary>
    /// Where the threshold was crossed: across the customer, or for one of its resources (<c>resource</c>).
    /// Absent on an alert recorded before resources.
    /// </summary>
    [JsonPropertyName("level")]
    public LevelKind? Level { get; init; }

    /// <summary>The <c>limit</c> property.</summary>
    [JsonPropertyName("limit")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal Limit { get; init; }

    /// <summary>
    /// The metric counting the usage; absent for a limit your app counts.
    /// </summary>
    [JsonPropertyName("metric_code")]
    public string? MetricCode { get; init; }

    /// <summary>The <c>period</c> property.</summary>
    [JsonPropertyName("period")]
    public required AlertPeriod Period { get; init; }

    /// <summary>
    /// With <c>level: resource_type</c>: the resource whose limit the usage crossed.
    /// </summary>
    [JsonPropertyName("resource")]
    public LevelResource? Resource { get; init; }

    /// <summary>The <c>subscription</c> property.</summary>
    [JsonPropertyName("subscription")]
    public SubscriptionRef? Subscription { get; init; }

    /// <summary>
    /// The percent of the limit crossed, <c>"100"</c> the limit itself. Rely on it rather than on
    /// the order of arrival.
    /// </summary>
    [JsonPropertyName("threshold_percent")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal ThresholdPercent { get; init; }

    /// <summary>The <c>used</c> property.</summary>
    [JsonPropertyName("used")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal Used { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(EntitlementAlertEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AsOf, other.AsOf)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(Exact, other.Exact)
        && global::Meteroid.Equality.Equal(Feature, other.Feature)
        && global::Meteroid.Equality.Equal(Level, other.Level)
        && global::Meteroid.Equality.Equal(Limit, other.Limit)
        && global::Meteroid.Equality.Equal(MetricCode, other.MetricCode)
        && global::Meteroid.Equality.Equal(Period, other.Period)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(ThresholdPercent, other.ThresholdPercent)
        && global::Meteroid.Equality.Equal(Used, other.Used)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AsOf));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(Exact));
        hash.Add(global::Meteroid.Equality.Hash(Feature));
        hash.Add(global::Meteroid.Equality.Hash(Level));
        hash.Add(global::Meteroid.Equality.Hash(Limit));
        hash.Add(global::Meteroid.Equality.Hash(MetricCode));
        hash.Add(global::Meteroid.Equality.Hash(Period));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(ThresholdPercent));
        hash.Add(global::Meteroid.Equality.Hash(Used));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
