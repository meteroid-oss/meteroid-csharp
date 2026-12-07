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
/// A charge the quote sells, as a plan's charge reads: its one price is the one quoted.
/// </summary>
public sealed partial record QuoteCharge
{
    /// <summary>
    /// Usage free each period before a per-unit price applies (metered quantities only).
    /// </summary>
    [JsonPropertyName("included")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Included { get; init; }

    /// <summary>
    /// Unique within the version; the product's name when left out.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The common composition the charge reads as; on a request, it fills <c>quantity</c> and
    /// <c>timing</c>.
    /// </summary>
    [JsonPropertyName("preset")]
    public Preset? Preset { get; init; }

    /// <summary>
    /// One per option, currency and cadence, 100 at most; ordered by option position, currency,
    /// cadence. Empty: the product is included for free.
    /// </summary>
    [JsonPropertyName("prices")]
    public IReadOnlyList<ChargePrice>? Prices { get; init; }

    /// <summary>
    /// The product, by code or id; responses name it by code.
    /// </summary>
    [JsonPropertyName("product")]
    public required string Product { get; init; }

    /// <summary>
    /// How many units it bills; none on a charge that includes its product for free.
    /// </summary>
    [JsonPropertyName("quantity")]
    public Quantity? Quantity { get; init; }

    /// <summary>
    /// When it bills; left out of a request, as the quantity implies.
    /// </summary>
    [JsonPropertyName("timing")]
    public Timing? Timing { get; init; }

    /// <summary>The <c>add_on</c> property.</summary>
    [JsonPropertyName("add_on")]
    public AddOnRef? AddOn { get; init; }

    /// <summary>
    /// The discount taken off its list price on the document, in percent.
    /// </summary>
    [JsonPropertyName("discount_percent")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? DiscountPercent { get; init; }

    /// <summary>The <c>origin</c> property.</summary>
    [JsonPropertyName("origin")]
    public required QuoteChargeOrigin Origin { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(QuoteCharge? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Included, other.Included)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Preset, other.Preset)
        && global::Meteroid.Equality.Equal(Prices, other.Prices)
        && global::Meteroid.Equality.Equal(Product, other.Product)
        && global::Meteroid.Equality.Equal(Quantity, other.Quantity)
        && global::Meteroid.Equality.Equal(Timing, other.Timing)
        && global::Meteroid.Equality.Equal(AddOn, other.AddOn)
        && global::Meteroid.Equality.Equal(DiscountPercent, other.DiscountPercent)
        && global::Meteroid.Equality.Equal(Origin, other.Origin)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Included));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Preset));
        hash.Add(global::Meteroid.Equality.Hash(Prices));
        hash.Add(global::Meteroid.Equality.Hash(Product));
        hash.Add(global::Meteroid.Equality.Hash(Quantity));
        hash.Add(global::Meteroid.Equality.Hash(Timing));
        hash.Add(global::Meteroid.Equality.Hash(AddOn));
        hash.Add(global::Meteroid.Equality.Hash(DiscountPercent));
        hash.Add(global::Meteroid.Equality.Hash(Origin));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
