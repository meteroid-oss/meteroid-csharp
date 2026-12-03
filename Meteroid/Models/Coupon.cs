// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>Coupon</c> object.</summary>
public sealed partial record Coupon
{
    /// <summary>The <c>archived_at</c> property.</summary>
    [JsonPropertyName("archived_at")]
    public DateTimeOffset? ArchivedAt { get; init; }

    /// <summary>
    /// A promotional-credit (<c>CREDIT</c>) code is stored upper-case; other codes as written. A code
    /// is redeemed by the coupon with exactly that code, else by the only live coupon equal to it
    /// ignoring the case of ASCII letters; several such coupons and no exact match make it
    /// ambiguous.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>The <c>created_at</c> property.</summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>The <c>description</c> property.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>The <c>disabled</c> property.</summary>
    [JsonPropertyName("disabled")]
    public required bool Disabled { get; init; }

    /// <summary>The <c>discount</c> property.</summary>
    [JsonPropertyName("discount")]
    public required CouponDiscount Discount { get; init; }

    /// <summary>
    /// Applies to billing periods starting within this many months of the first paid period: one
    /// whose service period (not invoice date) starts before that start plus these months. A free
    /// trial counts none; redemptions keep theirs. Neither this nor <c>recurring_value</c>: forever.
    /// </summary>
    [JsonPropertyName("duration_months")]
    public int? DurationMonths { get; init; }

    /// <summary>The <c>expires_at</c> property.</summary>
    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>The <c>id</c> property.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>The <c>plan_ids</c> property.</summary>
    [JsonPropertyName("plan_ids")]
    public required IReadOnlyList<string> PlanIds { get; init; }

    /// <summary>
    /// Invoices it discounts on a subscription, for coupons made before <c>duration_months</c>.
    /// </summary>
    [JsonPropertyName("recurring_value")]
    public int? RecurringValue { get; init; }

    /// <summary>The <c>redemption_count</c> property.</summary>
    [JsonPropertyName("redemption_count")]
    public required int RedemptionCount { get; init; }

    /// <summary>The <c>redemption_limit</c> property.</summary>
    [JsonPropertyName("redemption_limit")]
    public int? RedemptionLimit { get; init; }

    /// <summary>The <c>reusable</c> property.</summary>
    [JsonPropertyName("reusable")]
    public required bool Reusable { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Coupon? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ArchivedAt, other.ArchivedAt)
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(Disabled, other.Disabled)
        && global::Meteroid.Equality.Equal(Discount, other.Discount)
        && global::Meteroid.Equality.Equal(DurationMonths, other.DurationMonths)
        && global::Meteroid.Equality.Equal(ExpiresAt, other.ExpiresAt)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(PlanIds, other.PlanIds)
        && global::Meteroid.Equality.Equal(RecurringValue, other.RecurringValue)
        && global::Meteroid.Equality.Equal(RedemptionCount, other.RedemptionCount)
        && global::Meteroid.Equality.Equal(RedemptionLimit, other.RedemptionLimit)
        && global::Meteroid.Equality.Equal(Reusable, other.Reusable)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ArchivedAt));
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(Disabled));
        hash.Add(global::Meteroid.Equality.Hash(Discount));
        hash.Add(global::Meteroid.Equality.Hash(DurationMonths));
        hash.Add(global::Meteroid.Equality.Hash(ExpiresAt));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(PlanIds));
        hash.Add(global::Meteroid.Equality.Hash(RecurringValue));
        hash.Add(global::Meteroid.Equality.Hash(RedemptionCount));
        hash.Add(global::Meteroid.Equality.Hash(RedemptionLimit));
        hash.Add(global::Meteroid.Equality.Hash(Reusable));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
