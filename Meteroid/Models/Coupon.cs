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
/// A code customers redeem: it gives its own discount or promotional credit, or a catalog offer,
/// fixed when it is created.
/// </summary>
public sealed partial record Coupon
{
    /// <summary>
    /// The plans and add-ons it may be redeemed with.
    /// </summary>
    [JsonPropertyName("applies_to")]
    public required CouponAppliesTo AppliesTo { get; init; }

    /// <summary>
    /// Archived: no longer redeemable, its code free for a new coupon.
    /// </summary>
    [JsonPropertyName("archived")]
    public required bool Archived { get; init; }

    /// <summary>
    /// What customers redeem: exactly, else ignoring the case of ASCII letters when one live
    /// coupon matches so. A promotional credit code is stored upper-case.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>The <c>created_at</c> property.</summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>The <c>description</c> property.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Not redeemable until enabled again; its redemptions keep what they were given.
    /// </summary>
    [JsonPropertyName("disabled")]
    public required bool Disabled { get; init; }

    /// <summary>
    /// What it takes off; null for a coupon giving an offer.
    /// </summary>
    [JsonPropertyName("discount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required CouponDiscount? Discount { get; init; }

    /// <summary>
    /// How long it discounts a subscription it is redeemed on; null for promotional credit and a
    /// coupon giving an offer (its grants have their windows).
    /// </summary>
    [JsonPropertyName("duration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required Duration? Duration { get; init; }

    /// <summary>
    /// Absent: anyone with the code.
    /// </summary>
    [JsonPropertyName("eligibility")]
    public CouponEligibility? Eligibility { get; init; }

    /// <summary>
    /// Not redeemable from then on; its redemptions keep what they were given. Absent: it never
    /// expires.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>The <c>id</c> property.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// Absent: never redeemed.
    /// </summary>
    [JsonPropertyName("last_redemption_at")]
    public DateTimeOffset? LastRedemptionAt { get; init; }

    /// <summary>
    /// The catalog offer it gives; null for a coupon with a discount of its own.
    /// </summary>
    [JsonPropertyName("offer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required OfferRef? Offer { get; init; }

    /// <summary>
    /// How many times it was redeemed.
    /// </summary>
    [JsonPropertyName("redemption_count")]
    public required int RedemptionCount { get; init; }

    /// <summary>
    /// How many subscriptions may redeem it; none: no limit.
    /// </summary>
    [JsonPropertyName("redemption_limit")]
    public int? RedemptionLimit { get; init; }

    /// <summary>
    /// One customer may redeem it more than once.
    /// </summary>
    [JsonPropertyName("reusable")]
    public required bool Reusable { get; init; }

    /// <summary>The <c>updated_at</c> property.</summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Not redeemable before; none: from its creation.
    /// </summary>
    [JsonPropertyName("valid_from")]
    public DateTimeOffset? ValidFrom { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Coupon? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AppliesTo, other.AppliesTo)
        && global::Meteroid.Equality.Equal(Archived, other.Archived)
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(Disabled, other.Disabled)
        && global::Meteroid.Equality.Equal(Discount, other.Discount)
        && global::Meteroid.Equality.Equal(Duration, other.Duration)
        && global::Meteroid.Equality.Equal(Eligibility, other.Eligibility)
        && global::Meteroid.Equality.Equal(ExpiresAt, other.ExpiresAt)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(LastRedemptionAt, other.LastRedemptionAt)
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(RedemptionCount, other.RedemptionCount)
        && global::Meteroid.Equality.Equal(RedemptionLimit, other.RedemptionLimit)
        && global::Meteroid.Equality.Equal(Reusable, other.Reusable)
        && global::Meteroid.Equality.Equal(UpdatedAt, other.UpdatedAt)
        && global::Meteroid.Equality.Equal(ValidFrom, other.ValidFrom)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AppliesTo));
        hash.Add(global::Meteroid.Equality.Hash(Archived));
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(Disabled));
        hash.Add(global::Meteroid.Equality.Hash(Discount));
        hash.Add(global::Meteroid.Equality.Hash(Duration));
        hash.Add(global::Meteroid.Equality.Hash(Eligibility));
        hash.Add(global::Meteroid.Equality.Hash(ExpiresAt));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(LastRedemptionAt));
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(RedemptionCount));
        hash.Add(global::Meteroid.Equality.Hash(RedemptionLimit));
        hash.Add(global::Meteroid.Equality.Hash(Reusable));
        hash.Add(global::Meteroid.Equality.Hash(UpdatedAt));
        hash.Add(global::Meteroid.Equality.Hash(ValidFrom));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
