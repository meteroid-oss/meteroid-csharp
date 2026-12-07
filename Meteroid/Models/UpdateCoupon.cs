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
/// A merge patch: a field left out is unchanged, <c>null</c> clears it. The code, the redemption
/// limit and <c>reusable</c> never change. A coupon with a discount takes <c>discount</c> (replaced whole,
/// never switching between promotional credit and an invoice discount) and <c>duration</c>; a coupon
/// giving an offer takes <c>offer</c>.
/// </summary>
public sealed partial record UpdateCoupon
{
    /// <summary>The <c>applies_to</c> property.</summary>
    [JsonPropertyName("applies_to")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<CouponAppliesToPatch?>))]
    public MaybeUnset<CouponAppliesToPatch?> AppliesTo { get; init; }

    /// <summary>The <c>description</c> property.</summary>
    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> Description { get; init; }

    /// <summary>The <c>discount</c> property.</summary>
    [JsonPropertyName("discount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<CouponDiscount?>))]
    public MaybeUnset<CouponDiscount?> Discount { get; init; }

    /// <summary>
    /// <c>forever</c> or <c>months</c>; past redemptions keep theirs.
    /// </summary>
    [JsonPropertyName("duration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<DurationInput?>))]
    public MaybeUnset<DurationInput?> Duration { get; init; }

    /// <summary>The <c>eligibility</c> property.</summary>
    [JsonPropertyName("eligibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<CouponEligibility?>))]
    public MaybeUnset<CouponEligibility?> Eligibility { get; init; }

    /// <summary>The <c>expires_at</c> property.</summary>
    [JsonPropertyName("expires_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<DateTimeOffset?>))]
    public MaybeUnset<DateTimeOffset?> ExpiresAt { get; init; }

    /// <summary>
    /// The catalog offer it gives from its next redemption, by code or id; past redemptions keep
    /// what they were given.
    /// </summary>
    [JsonPropertyName("offer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> Offer { get; init; }

    /// <summary>The <c>valid_from</c> property.</summary>
    [JsonPropertyName("valid_from")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<DateTimeOffset?>))]
    public MaybeUnset<DateTimeOffset?> ValidFrom { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UpdateCoupon? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AppliesTo, other.AppliesTo)
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(Discount, other.Discount)
        && global::Meteroid.Equality.Equal(Duration, other.Duration)
        && global::Meteroid.Equality.Equal(Eligibility, other.Eligibility)
        && global::Meteroid.Equality.Equal(ExpiresAt, other.ExpiresAt)
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(ValidFrom, other.ValidFrom)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AppliesTo));
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(Discount));
        hash.Add(global::Meteroid.Equality.Hash(Duration));
        hash.Add(global::Meteroid.Equality.Hash(Eligibility));
        hash.Add(global::Meteroid.Equality.Hash(ExpiresAt));
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(ValidFrom));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
