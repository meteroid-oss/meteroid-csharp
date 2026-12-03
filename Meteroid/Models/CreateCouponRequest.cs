// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>CreateCouponRequest</c> object.</summary>
public sealed partial record CreateCouponRequest
{
    /// <summary>
    /// 1 to 64 ASCII letters, digits, hyphens or underscores. A promotional-credit (<c>CREDIT</c>) code
    /// is stored upper-case. Codes are matched as described on <c>Coupon.code</c>.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>The <c>description</c> property.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>The <c>discount</c> property.</summary>
    [JsonPropertyName("discount")]
    public required CouponDiscount Discount { get; init; }

    /// <summary>
    /// 1 to 120: applies to billing periods starting within this many months of the first paid
    /// period (see <c>Coupon.duration_months</c>). Not with <c>recurring_value</c>.
    /// </summary>
    [JsonPropertyName("duration_months")]
    public int? DurationMonths { get; init; }

    /// <summary>The <c>expires_at</c> property.</summary>
    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>The <c>plan_ids</c> property.</summary>
    [JsonPropertyName("plan_ids")]
    public IReadOnlyList<string>? PlanIds { get; init; }

    /// <summary>
    /// Invoices it discounts on a subscription. Not with <c>duration_months</c>.
    /// </summary>
    [JsonPropertyName("recurring_value")]
    public int? RecurringValue { get; init; }

    /// <summary>The <c>redemption_limit</c> property.</summary>
    [JsonPropertyName("redemption_limit")]
    public int? RedemptionLimit { get; init; }

    /// <summary>
    /// Whether one customer may redeem the coupon more than once. Must be false for a
    /// promotional-credit (<c>CREDIT</c>) coupon.
    /// </summary>
    [JsonPropertyName("reusable")]
    public bool? Reusable { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateCouponRequest? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(Discount, other.Discount)
        && global::Meteroid.Equality.Equal(DurationMonths, other.DurationMonths)
        && global::Meteroid.Equality.Equal(ExpiresAt, other.ExpiresAt)
        && global::Meteroid.Equality.Equal(PlanIds, other.PlanIds)
        && global::Meteroid.Equality.Equal(RecurringValue, other.RecurringValue)
        && global::Meteroid.Equality.Equal(RedemptionLimit, other.RedemptionLimit)
        && global::Meteroid.Equality.Equal(Reusable, other.Reusable)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(Discount));
        hash.Add(global::Meteroid.Equality.Hash(DurationMonths));
        hash.Add(global::Meteroid.Equality.Hash(ExpiresAt));
        hash.Add(global::Meteroid.Equality.Hash(PlanIds));
        hash.Add(global::Meteroid.Equality.Hash(RecurringValue));
        hash.Add(global::Meteroid.Equality.Hash(RedemptionLimit));
        hash.Add(global::Meteroid.Equality.Hash(Reusable));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
