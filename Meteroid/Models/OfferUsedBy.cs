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
/// What gives the offer: the plans naming it as their start offer, the coupons whose code gives
/// it; and how many subscriptions were given it.
/// </summary>
public sealed partial record OfferUsedBy
{
    /// <summary>The <c>coupons</c> property.</summary>
    [JsonPropertyName("coupons")]
    public required IReadOnlyList<CouponRef> Coupons { get; init; }

    /// <summary>The <c>plans</c> property.</summary>
    [JsonPropertyName("plans")]
    public required IReadOnlyList<PlanRef> Plans { get; init; }

    /// <summary>
    /// Subscriptions given it, those that never started aside.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public required long Subscriptions { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(OfferUsedBy? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Coupons, other.Coupons)
        && global::Meteroid.Equality.Equal(Plans, other.Plans)
        && global::Meteroid.Equality.Equal(Subscriptions, other.Subscriptions)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Coupons));
        hash.Add(global::Meteroid.Equality.Hash(Plans));
        hash.Add(global::Meteroid.Equality.Hash(Subscriptions));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
