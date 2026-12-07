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
/// Usage rated by its dimensions at rates the price holds, the most specific key winning.
/// </summary>
public sealed partial record DimensionRatesModel
{
    /// <summary>
    /// The usage event properties the rates are keyed by, in key order: 1 to 4.
    /// </summary>
    [JsonPropertyName("dimensions")]
    public required IReadOnlyList<string> Dimensions { get; init; }

    /// <summary>
    /// What happens to usage no rate matches; <c>hold</c> when left out.
    /// </summary>
    [JsonPropertyName("on_unmatched")]
    public Unmatched? OnUnmatched { get; init; }

    /// <summary>
    /// 1,000 rates at most.
    /// </summary>
    [JsonPropertyName("rates")]
    public required IReadOnlyList<DimensionRate> Rates { get; init; }

    /// <summary>
    /// <c>dimension_rates</c>: names this variant of <c>PriceModel</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "dimension_rates";

    /// <summary>
    /// Rates are per this many units (1000000: per 1M tokens).
    /// </summary>
    [JsonPropertyName("unit_size")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? UnitSize { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(DimensionRatesModel? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Dimensions, other.Dimensions)
        && global::Meteroid.Equality.Equal(OnUnmatched, other.OnUnmatched)
        && global::Meteroid.Equality.Equal(Rates, other.Rates)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(UnitSize, other.UnitSize)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Dimensions));
        hash.Add(global::Meteroid.Equality.Hash(OnUnmatched));
        hash.Add(global::Meteroid.Equality.Hash(Rates));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(UnitSize));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
