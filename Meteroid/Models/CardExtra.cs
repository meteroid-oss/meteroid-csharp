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
/// An item of a card, in the order it reads.
/// </summary>
public sealed partial record CardExtra
{
    /// <summary>
    /// <c>price</c> is per this many units.
    /// </summary>
    [JsonPropertyName("block_size")]
    public long? BlockSize { get; init; }

    /// <summary>
    /// How often a recurring item bills.
    /// </summary>
    [JsonPropertyName("cadence")]
    public Cadence? Cadence { get; init; }

    /// <summary>
    /// <c>price</c> is the lowest rate of its tiers: "from".
    /// </summary>
    [JsonPropertyName("from_lowest")]
    public required bool FromLowest { get; init; }

    /// <summary>
    /// Units free before <c>price</c> applies ("3 seats included"), a whole decimal string.
    /// </summary>
    [JsonPropertyName("included")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Included { get; init; }

    /// <summary>
    /// What it prices.
    /// </summary>
    [JsonPropertyName("kind")]
    public required ExtraKind Kind { get; init; }

    /// <summary>
    /// The card's price: the others read beside it.
    /// </summary>
    [JsonPropertyName("lead")]
    public required bool Lead { get; init; }

    /// <summary>
    /// The charge's name; empty for the base price.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// A share of the amount the usage sums, a decimal string: <c>"0.7"</c> for 0.7% of it. <c>price</c>
    /// is then absent.
    /// </summary>
    [JsonPropertyName("percent")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Percent { get; init; }

    /// <summary>
    /// A decimal string in the page's currency: the base price; per seat or unit; once; a
    /// pack's. Absent for usage at a rate card's or by-dimension rates, and levels whose overage
    /// varies.
    /// </summary>
    [JsonPropertyName("price")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Price { get; init; }

    /// <summary>
    /// What a unit is called ("seat", "request").
    /// </summary>
    [JsonPropertyName("unit")]
    public string? Unit { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CardExtra? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(BlockSize, other.BlockSize)
        && global::Meteroid.Equality.Equal(Cadence, other.Cadence)
        && global::Meteroid.Equality.Equal(FromLowest, other.FromLowest)
        && global::Meteroid.Equality.Equal(Included, other.Included)
        && global::Meteroid.Equality.Equal(Kind, other.Kind)
        && global::Meteroid.Equality.Equal(Lead, other.Lead)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Percent, other.Percent)
        && global::Meteroid.Equality.Equal(Price, other.Price)
        && global::Meteroid.Equality.Equal(Unit, other.Unit)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(BlockSize));
        hash.Add(global::Meteroid.Equality.Hash(Cadence));
        hash.Add(global::Meteroid.Equality.Hash(FromLowest));
        hash.Add(global::Meteroid.Equality.Hash(Included));
        hash.Add(global::Meteroid.Equality.Hash(Kind));
        hash.Add(global::Meteroid.Equality.Hash(Lead));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Percent));
        hash.Add(global::Meteroid.Equality.Hash(Price));
        hash.Add(global::Meteroid.Equality.Hash(Unit));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
