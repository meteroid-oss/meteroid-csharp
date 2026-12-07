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
/// A customer's usage over <c>[from, to)</c> that no subscription bills.
/// </summary>
public sealed partial record UnattributedUsage
{
    /// <summary>
    /// The start, inclusive.
    /// </summary>
    [JsonPropertyName("from")]
    public required DateTimeOffset From { get; init; }

    /// <summary>
    /// The stretches of usage no subscription bills, by metric.
    /// </summary>
    [JsonPropertyName("metrics")]
    public required IReadOnlyList<UnattributedMetricUsage> Metrics { get; init; }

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
    public bool Equals(UnattributedUsage? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(From, other.From)
        && global::Meteroid.Equality.Equal(Metrics, other.Metrics)
        && global::Meteroid.Equality.Equal(To, other.To)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(From));
        hash.Add(global::Meteroid.Equality.Hash(Metrics));
        hash.Add(global::Meteroid.Equality.Hash(To));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
