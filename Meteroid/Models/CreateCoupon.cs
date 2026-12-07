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
/// A coupon to create: exactly one of <c>discount</c> and <c>offer</c>. Its code, what it gives, its
/// redemption limit and <c>reusable</c> never change after, but the offer a coupon gives.
/// </summary>
public sealed partial record CreateCoupon
{
    /// <summary>
    /// The plans and add-ons it may be redeemed with; anything when left out. A coupon giving
    /// an offer is scoped to plans only.
    /// </summary>
    [JsonPropertyName("applies_to")]
    public CouponAppliesTo? AppliesTo { get; init; }

    /// <summary>
    /// 1 to 64 ASCII letters, digits, <c>-</c> or <c>_</c>, unique among live coupons ignoring case.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>The <c>description</c> property.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Its own discount or promotional credit.
    /// </summary>
    [JsonPropertyName("discount")]
    public CouponDiscount? Discount { get; init; }

    /// <summary>
    /// With a discount: <c>forever</c> when left out, else <c>months</c>. Promotional credit and a coupon
    /// giving an offer take none.
    /// </summary>
    [JsonPropertyName("duration")]
    public DurationInput? Duration { get; init; }

    /// <summary>
    /// Who may redeem it; anyone with the code when left out.
    /// </summary>
    [JsonPropertyName("eligibility")]
    public CouponEligibility? Eligibility { get; init; }

    /// <summary>
    /// Not redeemable from then on.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>
    /// The catalog offer it gives, by code or id: live, not archived.
    /// </summary>
    [JsonPropertyName("offer")]
    public string? Offer { get; init; }

    /// <summary>
    /// How many subscriptions may redeem it, 1 at least; no limit when left out.
    /// </summary>
    [JsonPropertyName("redemption_limit")]
    public int? RedemptionLimit { get; init; }

    /// <summary>
    /// Never on promotional credit, nor on a coupon giving an offer that gives credit.
    /// </summary>
    [JsonPropertyName("reusable")]
    public bool? Reusable { get; init; }

    /// <summary>
    /// Not redeemable before; before <c>expires_at</c> when both are sent.
    /// </summary>
    [JsonPropertyName("valid_from")]
    public DateTimeOffset? ValidFrom { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateCoupon? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AppliesTo, other.AppliesTo)
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(Discount, other.Discount)
        && global::Meteroid.Equality.Equal(Duration, other.Duration)
        && global::Meteroid.Equality.Equal(Eligibility, other.Eligibility)
        && global::Meteroid.Equality.Equal(ExpiresAt, other.ExpiresAt)
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(RedemptionLimit, other.RedemptionLimit)
        && global::Meteroid.Equality.Equal(Reusable, other.Reusable)
        && global::Meteroid.Equality.Equal(ValidFrom, other.ValidFrom)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AppliesTo));
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(Discount));
        hash.Add(global::Meteroid.Equality.Hash(Duration));
        hash.Add(global::Meteroid.Equality.Hash(Eligibility));
        hash.Add(global::Meteroid.Equality.Hash(ExpiresAt));
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(RedemptionLimit));
        hash.Add(global::Meteroid.Equality.Hash(Reusable));
        hash.Add(global::Meteroid.Equality.Hash(ValidFrom));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
