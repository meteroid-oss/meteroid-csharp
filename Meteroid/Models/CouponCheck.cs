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
/// Whether a code would be redeemed, what it names and gives, or why it is refused.
/// </summary>
public sealed partial record CouponCheck
{
    /// <summary>
    /// The coupon the code names; null when it names none.
    /// </summary>
    [JsonPropertyName("coupon")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required CouponRef? Coupon { get; init; }

    /// <summary>
    /// The catalog offer the coupon gives; null for a coupon with a discount of its own.
    /// </summary>
    [JsonPropertyName("offer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required OfferRef? Offer { get; init; }

    /// <summary>
    /// Null when <c>valid</c>.
    /// </summary>
    [JsonPropertyName("refusal")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required CouponRefusal? Refusal { get; init; }

    /// <summary>The <c>valid</c> property.</summary>
    [JsonPropertyName("valid")]
    public required bool Valid { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CouponCheck? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Coupon, other.Coupon)
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(Refusal, other.Refusal)
        && global::Meteroid.Equality.Equal(Valid, other.Valid)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Coupon));
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(Refusal));
        hash.Add(global::Meteroid.Equality.Hash(Valid));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
