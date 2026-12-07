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
/// What a card reads as its price.
/// </summary>
public sealed partial record CardPrice
{
    /// <summary>
    /// How often it bills; absent for a plan billing only usage or one-time charges.
    /// </summary>
    [JsonPropertyName("cadence")]
    public Cadence? Cadence { get; init; }

    /// <summary>
    /// The card's items in the order they read, one of them its <c>lead</c>.
    /// </summary>
    [JsonPropertyName("extras")]
    public required IReadOnlyList<CardExtra> Extras { get; init; }

    /// <summary>
    /// The price is the lowest of several levels: "from".
    /// </summary>
    [JsonPropertyName("from_lowest")]
    public required bool FromLowest { get; init; }

    /// <summary>
    /// A decimal string in the page's currency: the card's lead price.
    /// </summary>
    [JsonPropertyName("lead_price")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal LeadPrice { get; init; }

    /// <summary>
    /// The usage levels a visitor picks between, the card's amount reading the lowest.
    /// </summary>
    [JsonPropertyName("levels")]
    public CardLevels? Levels { get; init; }

    /// <summary>
    /// <c>lead_price</c> per month, for a price billed on a longer period.
    /// </summary>
    [JsonPropertyName("monthly_equivalent")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? MonthlyEquivalent { get; init; }

    /// <summary>
    /// A charge could not be shown: never read as free.
    /// </summary>
    [JsonPropertyName("partial")]
    public required bool Partial { get; init; }

    /// <summary>
    /// The percent saved paying <c>lead_price</c> each <c>cadence</c> rather than the monthly price each
    /// month, whole, rounded down (<c>"16"</c>); none unless something is saved.
    /// </summary>
    [JsonPropertyName("saving_percent")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? SavingPercent { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CardPrice? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Cadence, other.Cadence)
        && global::Meteroid.Equality.Equal(Extras, other.Extras)
        && global::Meteroid.Equality.Equal(FromLowest, other.FromLowest)
        && global::Meteroid.Equality.Equal(LeadPrice, other.LeadPrice)
        && global::Meteroid.Equality.Equal(Levels, other.Levels)
        && global::Meteroid.Equality.Equal(MonthlyEquivalent, other.MonthlyEquivalent)
        && global::Meteroid.Equality.Equal(Partial, other.Partial)
        && global::Meteroid.Equality.Equal(SavingPercent, other.SavingPercent)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Cadence));
        hash.Add(global::Meteroid.Equality.Hash(Extras));
        hash.Add(global::Meteroid.Equality.Hash(FromLowest));
        hash.Add(global::Meteroid.Equality.Hash(LeadPrice));
        hash.Add(global::Meteroid.Equality.Hash(Levels));
        hash.Add(global::Meteroid.Equality.Hash(MonthlyEquivalent));
        hash.Add(global::Meteroid.Equality.Hash(Partial));
        hash.Add(global::Meteroid.Equality.Hash(SavingPercent));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
