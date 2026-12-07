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
/// A tier of a graduated or volume price: it runs from <c>first_unit</c> up to the next tier's.
/// </summary>
public sealed partial record Tier
{
    /// <summary>
    /// The first unit the tier prices, a whole decimal string; the first tier starts at <c>"0"</c>,
    /// the next ones strictly above.
    /// </summary>
    [JsonPropertyName("first_unit")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal FirstUnit { get; init; }

    /// <summary>
    /// The most the tier bills: its units' amount and <c>flat_fee</c> together, capped.
    /// </summary>
    [JsonPropertyName("flat_cap")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? FlatCap { get; init; }

    /// <summary>
    /// A fee for reaching the tier, added to its units' amount.
    /// </summary>
    [JsonPropertyName("flat_fee")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? FlatFee { get; init; }

    /// <summary>
    /// Per unit in the tier, a decimal string in the currency's major unit.
    /// </summary>
    [JsonPropertyName("unit_price")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal UnitPrice { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Tier? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(FirstUnit, other.FirstUnit)
        && global::Meteroid.Equality.Equal(FlatCap, other.FlatCap)
        && global::Meteroid.Equality.Equal(FlatFee, other.FlatFee)
        && global::Meteroid.Equality.Equal(UnitPrice, other.UnitPrice)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(FirstUnit));
        hash.Add(global::Meteroid.Equality.Hash(FlatCap));
        hash.Add(global::Meteroid.Equality.Hash(FlatFee));
        hash.Add(global::Meteroid.Equality.Hash(UnitPrice));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
