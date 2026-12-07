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
/// A code redeemed on the subscription. A code with its own discount carries the discount as it
/// was redeemed (<c>id</c>, <c>duration</c>, its dates and <c>applied_count</c>); a code giving a catalog offer
/// names the offer, its grants carrying what it gives (<c>grants</c>).
/// </summary>
public sealed partial record AppliedCoupon
{
    /// <summary>
    /// Invoices it discounted; absent before the first.
    /// </summary>
    [JsonPropertyName("applied_count")]
    public int? AppliedCount { get; init; }

    /// <summary>
    /// The coupon whose code was redeemed.
    /// </summary>
    [JsonPropertyName("coupon")]
    public required CouponRef Coupon { get; init; }

    /// <summary>
    /// How long it discounts, as redeemed (an edit of the coupon reaches later redemptions
    /// only); absent for credit and for a code giving an offer.
    /// </summary>
    [JsonPropertyName("duration")]
    public Duration? Duration { get; init; }

    /// <summary>
    /// Exclusive: the day it stops discounting, for one lasting months.
    /// </summary>
    [JsonPropertyName("end_date")]
    public DateOnly? EndDate { get; init; }

    /// <summary>
    /// The redemption of a code with its own discount, as a grant's <c>applied_coupon</c> names
    /// one; absent for a code giving a catalog offer.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The catalog offer the code gives; absent for a code with its own discount.
    /// </summary>
    [JsonPropertyName("offer")]
    public OfferRef? Offer { get; init; }

    /// <summary>
    /// When the code was redeemed.
    /// </summary>
    [JsonPropertyName("redeemed_at")]
    public required DateTimeOffset RedeemedAt { get; init; }

    /// <summary>
    /// The first day of the first period it discounts.
    /// </summary>
    [JsonPropertyName("start_date")]
    public DateOnly? StartDate { get; init; }

    /// <summary>
    /// Where the redemption stands.
    /// </summary>
    [JsonPropertyName("status")]
    public required AppliedCouponStatus Status { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(AppliedCoupon? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AppliedCount, other.AppliedCount)
        && global::Meteroid.Equality.Equal(Coupon, other.Coupon)
        && global::Meteroid.Equality.Equal(Duration, other.Duration)
        && global::Meteroid.Equality.Equal(EndDate, other.EndDate)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(RedeemedAt, other.RedeemedAt)
        && global::Meteroid.Equality.Equal(StartDate, other.StartDate)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AppliedCount));
        hash.Add(global::Meteroid.Equality.Hash(Coupon));
        hash.Add(global::Meteroid.Equality.Hash(Duration));
        hash.Add(global::Meteroid.Equality.Hash(EndDate));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(RedeemedAt));
        hash.Add(global::Meteroid.Equality.Hash(StartDate));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
