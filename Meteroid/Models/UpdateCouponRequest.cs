// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>UpdateCouponRequest</c> object.</summary>
public sealed partial record UpdateCouponRequest
{
    /// <summary>
    /// Makes it last forever instead of a number of months. Not with <c>duration_months</c>.
    /// </summary>
    [JsonPropertyName("clear_duration_months")]
    public bool? ClearDurationMonths { get; init; }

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
    /// 1 to 120: applies to billing periods starting within this many months of the first paid
    /// period (see <c>Coupon.duration_months</c>). Not on a coupon counting invoices or a credit.
    /// Existing redemptions keep the months they were made with.
    /// </summary>
    [JsonPropertyName("duration_months")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<int?>))]
    public MaybeUnset<int?> DurationMonths { get; init; }

    /// <summary>The <c>plan_ids</c> property.</summary>
    [JsonPropertyName("plan_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyList<string>?>))]
    public MaybeUnset<IReadOnlyList<string>?> PlanIds { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UpdateCouponRequest? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ClearDurationMonths, other.ClearDurationMonths)
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(Discount, other.Discount)
        && global::Meteroid.Equality.Equal(DurationMonths, other.DurationMonths)
        && global::Meteroid.Equality.Equal(PlanIds, other.PlanIds)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ClearDurationMonths));
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(Discount));
        hash.Add(global::Meteroid.Equality.Hash(DurationMonths));
        hash.Add(global::Meteroid.Equality.Hash(PlanIds));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
