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
/// How a rollout moves each subscription: dates, prices and who decides.
/// </summary>
public sealed partial record RolloutSettings
{
    /// <summary>
    /// No price rises more than this percent.
    /// </summary>
    [JsonPropertyName("cap_percent")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? CapPercent { get; init; }

    /// <summary>The <c>contract_cap</c> property.</summary>
    [JsonPropertyName("contract_cap")]
    public required RolloutContractCap ContractCap { get; init; }

    /// <summary>The <c>delay_months</c> property.</summary>
    [JsonPropertyName("delay_months")]
    public required int DelayMonths { get; init; }

    /// <summary>The <c>negotiated</c> property.</summary>
    [JsonPropertyName("negotiated")]
    public required RolloutNegotiatedPrices Negotiated { get; init; }

    /// <summary>
    /// Days its customer is told ahead: nothing moves sooner.
    /// </summary>
    [JsonPropertyName("notice_days")]
    public required int NoticeDays { get; init; }

    /// <summary>
    /// Whether customers are told of their change.
    /// </summary>
    [JsonPropertyName("notify")]
    public required bool Notify { get; init; }

    /// <summary>
    /// Between half the shock line and it, half of each price change first.
    /// </summary>
    [JsonPropertyName("ramp")]
    public required bool Ramp { get; init; }

    /// <summary>
    /// Days an owner has to decide once scheduled.
    /// </summary>
    [JsonPropertyName("review_days")]
    public required int ReviewDays { get; init; }

    /// <summary>The <c>review_default</c> property.</summary>
    [JsonPropertyName("review_default")]
    public required RolloutReviewDefault ReviewDefault { get; init; }

    /// <summary>The <c>sales_led</c> property.</summary>
    [JsonPropertyName("sales_led")]
    public required RolloutSalesLed SalesLed { get; init; }

    /// <summary>
    /// Over it, a self-serve increase is delayed by <c>delay_months</c>; absent: never.
    /// </summary>
    [JsonPropertyName("shock_percent")]
    public int? ShockPercent { get; init; }

    /// <summary>
    /// Nothing moves before it.
    /// </summary>
    [JsonPropertyName("start_after")]
    public DateOnly? StartAfter { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RolloutSettings? other) =>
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
