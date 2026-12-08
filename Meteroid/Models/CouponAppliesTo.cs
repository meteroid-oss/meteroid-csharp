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
/// What a coupon may be redeemed with, and the charges it discounts. Neither plans nor add-ons:
/// anything. Scoped to add-ons only, it discounts their lines alone. A coupon giving an offer is
/// scoped to plans only.
/// </summary>
public sealed partial record CouponAppliesTo
{
    /// <summary>
    /// By code (id or code on input).
    /// </summary>
    [JsonPropertyName("add_ons")]
    public IReadOnlyList<string>? AddOns { get; init; }

    /// <summary>
    /// The kinds of charge alone its discount takes off ("fixed fees only"); neither these nor
    /// <c>products</c>: every charge. Not with <c>products</c>.
    /// </summary>
    [JsonPropertyName("charge_kinds")]
    public IReadOnlyList<CouponChargeKind>? ChargeKinds { get; init; }

    /// <summary>
    /// By code (id or code on input).
    /// </summary>
    [JsonPropertyName("plans")]
    public IReadOnlyList<string>? Plans { get; init; }

    /// <summary>
    /// The products whose charges alone its discount takes off, by code (id or code on input).
    /// Not with <c>charge_kinds</c>.
    /// </summary>
    [JsonPropertyName("products")]
    public IReadOnlyList<string>? Products { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CouponAppliesTo? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(ChargeKinds, other.ChargeKinds)
        && global::Meteroid.Equality.Equal(Plans, other.Plans)
        && global::Meteroid.Equality.Equal(Products, other.Products)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOns));
        hash.Add(global::Meteroid.Equality.Hash(ChargeKinds));
        hash.Add(global::Meteroid.Equality.Hash(Plans));
        hash.Add(global::Meteroid.Equality.Hash(Products));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
