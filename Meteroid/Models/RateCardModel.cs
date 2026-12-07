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
/// Usage rated by a rate card's dated rates.
/// </summary>
public sealed partial record RateCardModel
{
    /// <summary>
    /// Scales every rate of the card (1.2: 20% over the card).
    /// </summary>
    [JsonPropertyName("multiplier")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Multiplier { get; init; }

    /// <summary>
    /// The price's own rate for these exact keys, in the card's dimensions, unscaled: it wins over
    /// the card's entry of the same key, never over a more specific one.
    /// </summary>
    [JsonPropertyName("overrides")]
    public IReadOnlyList<DimensionRate>? Overrides { get; init; }

    /// <summary>
    /// The rate card, by code or id.
    /// </summary>
    [JsonPropertyName("rate_card")]
    public required string RateCard { get; init; }

    /// <summary>
    /// <c>rate_card</c>: names this variant of <c>PriceModel</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "rate_card";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RateCardModel? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Multiplier, other.Multiplier)
        && global::Meteroid.Equality.Equal(Overrides, other.Overrides)
        && global::Meteroid.Equality.Equal(RateCard, other.RateCard)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Multiplier));
        hash.Add(global::Meteroid.Equality.Hash(Overrides));
        hash.Add(global::Meteroid.Equality.Hash(RateCard));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
