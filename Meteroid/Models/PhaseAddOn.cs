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
/// An add-on over a phase: added at its catalog price, at one amount (<c>price</c>), a price of any
/// model (<c>model</c>), another catalog price of its product (<c>price_id</c>) or <c>free</c>, or <c>removed</c>.
/// One the phase adds and the next leaves out ends there.
/// </summary>
public sealed partial record PhaseAddOn
{
    /// <summary>
    /// By its id or its code; responses name it by code.
    /// </summary>
    [JsonPropertyName("add_on")]
    public required string AddOn { get; init; }

    /// <summary>The <c>free</c> property.</summary>
    [JsonPropertyName("free")]
    public bool? Free { get; init; }

    /// <summary>
    /// A price of any model, in the subscription's currency and major units: the add-on keeps
    /// how it bills its product.
    /// </summary>
    [JsonPropertyName("model")]
    public PriceModel? Model { get; init; }

    /// <summary>
    /// Read only.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// One amount, in the subscription's currency.
    /// </summary>
    [JsonPropertyName("price")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Price { get; init; }

    /// <summary>
    /// A catalog price of the add-on's product, in the subscription's currency.
    /// </summary>
    [JsonPropertyName("price_id")]
    public string? PriceId { get; init; }

    /// <summary>
    /// Instances held, 1 to 2147483647; 1 when left out.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; init; }

    /// <summary>The <c>removed</c> property.</summary>
    [JsonPropertyName("removed")]
    public bool? Removed { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PhaseAddOn? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOn, other.AddOn)
        && global::Meteroid.Equality.Equal(Free, other.Free)
        && global::Meteroid.Equality.Equal(Model, other.Model)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Price, other.Price)
        && global::Meteroid.Equality.Equal(PriceId, other.PriceId)
        && global::Meteroid.Equality.Equal(Quantity, other.Quantity)
        && global::Meteroid.Equality.Equal(Removed, other.Removed)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOn));
        hash.Add(global::Meteroid.Equality.Hash(Free));
        hash.Add(global::Meteroid.Equality.Hash(Model));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Price));
        hash.Add(global::Meteroid.Equality.Hash(PriceId));
        hash.Add(global::Meteroid.Equality.Hash(Quantity));
        hash.Add(global::Meteroid.Equality.Hash(Removed));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
