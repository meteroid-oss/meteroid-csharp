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
/// How a <c>LIMIT</c> feature is counted.
/// </summary>
public sealed partial record FeatureLimitSpec
{
    /// <summary>The <c>counted_by</c> property.</summary>
    [JsonPropertyName("counted_by")]
    public required LimitCountedBy CountedBy { get; init; }

    /// <summary>
    /// <c>CREDITS</c> only.
    /// </summary>
    [JsonPropertyName("credit_unit_id")]
    public string? CreditUnitId { get; init; }

    /// <summary>The <c>metric_id</c> property.</summary>
    [JsonPropertyName("metric_id")]
    public string? MetricId { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(FeatureLimitSpec? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(CountedBy, other.CountedBy)
        && global::Meteroid.Equality.Equal(CreditUnitId, other.CreditUnitId)
        && global::Meteroid.Equality.Equal(MetricId, other.MetricId)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(CountedBy));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnitId));
        hash.Add(global::Meteroid.Equality.Hash(MetricId));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
