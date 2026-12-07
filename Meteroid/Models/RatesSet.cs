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
/// What a batch of rates did, and the card as of its day.
/// </summary>
public sealed partial record RatesSet
{
    /// <summary>
    /// Rates added.
    /// </summary>
    [JsonPropertyName("inserted")]
    public required long Inserted { get; init; }

    /// <summary>
    /// The card as of the batch's day.
    /// </summary>
    [JsonPropertyName("rate_card")]
    public required RateCard RateCard { get; init; }

    /// <summary>
    /// Keys removed.
    /// </summary>
    [JsonPropertyName("removed")]
    public required long Removed { get; init; }

    /// <summary>
    /// Scheduled rates the batch replaced or withdrew.
    /// </summary>
    [JsonPropertyName("replaced")]
    public required long Replaced { get; init; }

    /// <summary>
    /// Rates already in force, or already there: left as they were.
    /// </summary>
    [JsonPropertyName("unchanged")]
    public required long Unchanged { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RatesSet? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Inserted, other.Inserted)
        && global::Meteroid.Equality.Equal(RateCard, other.RateCard)
        && global::Meteroid.Equality.Equal(Removed, other.Removed)
        && global::Meteroid.Equality.Equal(Replaced, other.Replaced)
        && global::Meteroid.Equality.Equal(Unchanged, other.Unchanged)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Inserted));
        hash.Add(global::Meteroid.Equality.Hash(RateCard));
        hash.Add(global::Meteroid.Equality.Hash(Removed));
        hash.Add(global::Meteroid.Equality.Hash(Replaced));
        hash.Add(global::Meteroid.Equality.Hash(Unchanged));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
