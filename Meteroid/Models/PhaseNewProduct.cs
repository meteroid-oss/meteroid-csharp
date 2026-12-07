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
/// A charge for a product the phase makes, in the plan's product family and outside the
/// catalog, when the phase is set: a charge's composition and its one price in the
/// subscription's currency.
/// </summary>
public sealed partial record PhaseNewProduct
{
    /// <summary>
    /// Usage free each period before a per-unit price applies (metered quantities only).
    /// </summary>
    [JsonPropertyName("included")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Included { get; init; }

    /// <summary>
    /// The product's name, 1 to 255 characters; the charge's too.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>The <c>preset</c> property.</summary>
    [JsonPropertyName("preset")]
    public Preset? Preset { get; init; }

    /// <summary>
    /// One, in the subscription's currency, <c>*</c>.
    /// </summary>
    [JsonPropertyName("prices")]
    public IReadOnlyList<ChargePrice>? Prices { get; init; }

    /// <summary>The <c>quantity</c> property.</summary>
    [JsonPropertyName("quantity")]
    public Quantity? Quantity { get; init; }

    /// <summary>The <c>timing</c> property.</summary>
    [JsonPropertyName("timing")]
    public Timing? Timing { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PhaseNewProduct? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Included, other.Included)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Preset, other.Preset)
        && global::Meteroid.Equality.Equal(Prices, other.Prices)
        && global::Meteroid.Equality.Equal(Quantity, other.Quantity)
        && global::Meteroid.Equality.Equal(Timing, other.Timing)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Included));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Preset));
        hash.Add(global::Meteroid.Equality.Hash(Prices));
        hash.Add(global::Meteroid.Equality.Hash(Quantity));
        hash.Add(global::Meteroid.Equality.Hash(Timing));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
