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
/// A limit's policy. A limit counted by your app never resets and is <c>DENY_NEW</c>.
/// </summary>
public sealed partial record FeaturePolicy
{
    /// <summary>The <c>at_limit</c> property.</summary>
    [JsonPropertyName("at_limit")]
    public required PolicyAtLimit AtLimit { get; init; }

    /// <summary>The <c>grace_pct</c> property.</summary>
    [JsonPropertyName("grace_pct")]
    public int? GracePct { get; init; }

    /// <summary>
    /// <c>CALENDAR</c>, <c>FIXED</c> and <c>SLIDING</c> only.
    /// </summary>
    [JsonPropertyName("period")]
    public PolicyPeriod? Period { get; init; }

    /// <summary>The <c>resets</c> property.</summary>
    [JsonPropertyName("resets")]
    public required PolicyResets Resets { get; init; }

    /// <summary>
    /// Percents of the limit at which an alert is sent, ascending.
    /// </summary>
    [JsonPropertyName("thresholds")]
    public IReadOnlyList<int>? Thresholds { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(FeaturePolicy? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AtLimit, other.AtLimit)
        && global::Meteroid.Equality.Equal(GracePct, other.GracePct)
        && global::Meteroid.Equality.Equal(Period, other.Period)
        && global::Meteroid.Equality.Equal(Resets, other.Resets)
        && global::Meteroid.Equality.Equal(Thresholds, other.Thresholds)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AtLimit));
        hash.Add(global::Meteroid.Equality.Hash(GracePct));
        hash.Add(global::Meteroid.Equality.Hash(Period));
        hash.Add(global::Meteroid.Equality.Hash(Resets));
        hash.Add(global::Meteroid.Equality.Hash(Thresholds));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
