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
/// An offer was applied to a subscription: its plan's start offer or a catalog offer at its
/// creation, one a coupon's code, the cancel flow or a signed quote gives, or one applied to the
/// running subscription. Sent once per application.
/// </summary>
public sealed partial record OfferAppliedEventData
{
    /// <summary>The <c>applied_at</c> property.</summary>
    [JsonPropertyName("applied_at")]
    public required DateTimeOffset AppliedAt { get; init; }

    /// <summary>
    /// The coupon whose code gave it.
    /// </summary>
    [JsonPropertyName("coupon")]
    public CouponRef? Coupon { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// The grants it gives, as the subscription's <c>grants</c> read them.
    /// </summary>
    [JsonPropertyName("grants")]
    public required IReadOnlyList<SubscriptionGrant> Grants { get; init; }

    /// <summary>
    /// The offer applied.
    /// </summary>
    [JsonPropertyName("offer")]
    public required OfferRef Offer { get; init; }

    /// <summary>
    /// How it came to the subscription.
    /// </summary>
    [JsonPropertyName("source")]
    public required OfferGrantSourceType Source { get; init; }

    /// <summary>
    /// The subscription, as <c>GET /subscriptions/{id}</c> reads it.
    /// </summary>
    [JsonPropertyName("subscription")]
    public required Subscription Subscription { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(OfferAppliedEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AppliedAt, other.AppliedAt)
        && global::Meteroid.Equality.Equal(Coupon, other.Coupon)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(Grants, other.Grants)
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(Source, other.Source)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AppliedAt));
        hash.Add(global::Meteroid.Equality.Hash(Coupon));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(Grants));
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(Source));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
