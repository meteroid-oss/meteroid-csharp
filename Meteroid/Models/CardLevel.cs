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
/// A usage level a visitor may pick on a card.
/// </summary>
public sealed partial record CardLevel
{
    /// <summary>
    /// The usage included each period, in the metric's unit, a whole decimal string.
    /// </summary>
    [JsonPropertyName("included")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal Included { get; init; }

    /// <summary>
    /// <c>price</c> per month, for a card billed on a longer period.
    /// </summary>
    [JsonPropertyName("monthly_equivalent")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? MonthlyEquivalent { get; init; }

    /// <summary>
    /// Per unit used above <c>included</c>; none when priced in a credit unit or left off the card.
    /// </summary>
    [JsonPropertyName("overage_rate")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? OverageRate { get; init; }

    /// <summary>
    /// The card's price with this level, a decimal string in the page's currency.
    /// </summary>
    [JsonPropertyName("price")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal Price { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CardLevel? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Included, other.Included)
        && global::Meteroid.Equality.Equal(MonthlyEquivalent, other.MonthlyEquivalent)
        && global::Meteroid.Equality.Equal(OverageRate, other.OverageRate)
        && global::Meteroid.Equality.Equal(Price, other.Price)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Included));
        hash.Add(global::Meteroid.Equality.Hash(MonthlyEquivalent));
        hash.Add(global::Meteroid.Equality.Hash(OverageRate));
        hash.Add(global::Meteroid.Equality.Hash(Price));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
