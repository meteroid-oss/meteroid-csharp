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
/// A product family's pricing page: its self-serve ladder, one card per plan, priced in one
/// currency and one option.
/// </summary>
public sealed partial record PricingPage
{
    /// <summary>
    /// One per plan of the ladder sold in the currency or by contacting sales, in ladder order;
    /// none for an unlisted plan (<c>listing.unlisted</c>).
    /// </summary>
    [JsonPropertyName("cards")]
    public required IReadOnlyList<PricingCard> Cards { get; init; }

    /// <summary>
    /// The currencies a visitor switches between: those the ladder is sold in.
    /// </summary>
    [JsonPropertyName("currencies")]
    public required IReadOnlyList<string> Currencies { get; init; }

    /// <summary>
    /// The currency the page is priced in (ISO 4217).
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// The product family.
    /// </summary>
    [JsonPropertyName("family")]
    public required ProductFamilyRef Family { get; init; }

    /// <summary>
    /// The product family's name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// The alias of the option shown; none when no plan is sold in the currency.
    /// </summary>
    [JsonPropertyName("option")]
    public string? Option { get; init; }

    /// <summary>
    /// The options a visitor switches between.
    /// </summary>
    [JsonPropertyName("options")]
    public required IReadOnlyList<PageOption> Options { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PricingPage? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Cards, other.Cards)
        && global::Meteroid.Equality.Equal(Currencies, other.Currencies)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Family, other.Family)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Option, other.Option)
        && global::Meteroid.Equality.Equal(Options, other.Options)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Cards));
        hash.Add(global::Meteroid.Equality.Hash(Currencies));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Family));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Option));
        hash.Add(global::Meteroid.Equality.Hash(Options));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
