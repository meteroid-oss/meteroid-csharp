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
/// A setting left out takes its default.
/// </summary>
public sealed partial record RolloutSettingsInput
{
    /// <summary>
    /// No cap when left out.
    /// </summary>
    [JsonPropertyName("cap_percent")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? CapPercent { get; init; }

    /// <summary>
    /// <c>contract_uplift</c> by default.
    /// </summary>
    [JsonPropertyName("contract_cap")]
    public RolloutContractCap? ContractCap { get; init; }

    /// <summary>
    /// 6 by default, at most 36.
    /// </summary>
    [JsonPropertyName("delay_months")]
    public int? DelayMonths { get; init; }

    /// <summary>
    /// <c>keep_discount</c> by default.
    /// </summary>
    [JsonPropertyName("negotiated")]
    public RolloutNegotiatedPrices? Negotiated { get; init; }

    /// <summary>
    /// 30 by default, at most 365.
    /// </summary>
    [JsonPropertyName("notice_days")]
    public int? NoticeDays { get; init; }

    /// <summary>
    /// True by default: customers are told of their change.
    /// </summary>
    [JsonPropertyName("notify")]
    public bool? Notify { get; init; }

    /// <summary>
    /// False by default.
    /// </summary>
    [JsonPropertyName("ramp")]
    public bool? Ramp { get; init; }

    /// <summary>
    /// 14 by default, at most 90.
    /// </summary>
    [JsonPropertyName("review_days")]
    public int? ReviewDays { get; init; }

    /// <summary>
    /// <c>keep</c> by default.
    /// </summary>
    [JsonPropertyName("review_default")]
    public RolloutReviewDefault? ReviewDefault { get; init; }

    /// <summary>
    /// <c>owner_review</c> by default.
    /// </summary>
    [JsonPropertyName("sales_led")]
    public RolloutSalesLed? SalesLed { get; init; }

    /// <summary>
    /// Left out, no increase is delayed.
    /// </summary>
    [JsonPropertyName("shock_percent")]
    public int? ShockPercent { get; init; }

    /// <summary>The <c>start_after</c> property.</summary>
    [JsonPropertyName("start_after")]
    public DateOnly? StartAfter { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RolloutSettingsInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(CapPercent, other.CapPercent)
        && global::Meteroid.Equality.Equal(ContractCap, other.ContractCap)
        && global::Meteroid.Equality.Equal(DelayMonths, other.DelayMonths)
        && global::Meteroid.Equality.Equal(Negotiated, other.Negotiated)
        && global::Meteroid.Equality.Equal(NoticeDays, other.NoticeDays)
        && global::Meteroid.Equality.Equal(Notify, other.Notify)
        && global::Meteroid.Equality.Equal(Ramp, other.Ramp)
        && global::Meteroid.Equality.Equal(ReviewDays, other.ReviewDays)
        && global::Meteroid.Equality.Equal(ReviewDefault, other.ReviewDefault)
        && global::Meteroid.Equality.Equal(SalesLed, other.SalesLed)
        && global::Meteroid.Equality.Equal(ShockPercent, other.ShockPercent)
        && global::Meteroid.Equality.Equal(StartAfter, other.StartAfter)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(CapPercent));
        hash.Add(global::Meteroid.Equality.Hash(ContractCap));
        hash.Add(global::Meteroid.Equality.Hash(DelayMonths));
        hash.Add(global::Meteroid.Equality.Hash(Negotiated));
        hash.Add(global::Meteroid.Equality.Hash(NoticeDays));
        hash.Add(global::Meteroid.Equality.Hash(Notify));
        hash.Add(global::Meteroid.Equality.Hash(Ramp));
        hash.Add(global::Meteroid.Equality.Hash(ReviewDays));
        hash.Add(global::Meteroid.Equality.Hash(ReviewDefault));
        hash.Add(global::Meteroid.Equality.Hash(SalesLed));
        hash.Add(global::Meteroid.Equality.Hash(ShockPercent));
        hash.Add(global::Meteroid.Equality.Hash(StartAfter));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
