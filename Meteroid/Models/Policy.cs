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
/// How a limit behaves: when its usage resets and what reaching it does. The feature holds it;
/// a <c>set</c> row may give one of its own.
/// </summary>
public sealed partial record Policy
{
    /// <summary>The <c>at_limit</c> property.</summary>
    [JsonPropertyName("at_limit")]
    public required AtLimit AtLimit { get; init; }

    /// <summary>
    /// <c>deny</c> only: how far past the limit usage is still allowed, a whole percent of the limit
    /// (<c>"10"</c>); <c>"0"</c> when left out.
    /// </summary>
    [JsonPropertyName("grace_percent")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? GracePercent { get; init; }

    /// <summary>
    /// When the usage counted against the limit starts again from zero. A limit your app counts
    /// never resets. <c>billing_cycle</c> follows the subscription; with none, each calendar month.
    /// </summary>
    [JsonPropertyName("resets")]
    public required Reset Resets { get; init; }

    /// <summary>
    /// Whole percents of the limit at which an alert is sent (<c>["80", "100"]</c>), at most 10.
    /// </summary>
    [JsonPropertyName("threshold_percents")]
    public IReadOnlyList<string>? ThresholdPercents { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Policy? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AtLimit, other.AtLimit)
        && global::Meteroid.Equality.Equal(GracePercent, other.GracePercent)
        && global::Meteroid.Equality.Equal(Resets, other.Resets)
        && global::Meteroid.Equality.Equal(ThresholdPercents, other.ThresholdPercents)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AtLimit));
        hash.Add(global::Meteroid.Equality.Hash(GracePercent));
        hash.Add(global::Meteroid.Equality.Hash(Resets));
        hash.Add(global::Meteroid.Equality.Hash(ThresholdPercents));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
