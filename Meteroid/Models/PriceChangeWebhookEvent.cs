// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>PriceChangeWebhookEvent</c> object.</summary>
public sealed partial record PriceChangeWebhookEvent
{
    /// <summary>
    /// The same after the change.
    /// </summary>
    [JsonPropertyName("after_amount")]
    public long? AfterAmount { get; init; }

    /// <summary>
    /// A billing period's recurring amount before the change, in minor units, coupons taken off
    /// and usage aside; absent when the date is past what can be projected.
    /// </summary>
    [JsonPropertyName("before_amount")]
    public long? BeforeAmount { get; init; }

    /// <summary>The <c>currency</c> property.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>The <c>customer_id</c> property.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>
    /// When the whole change is in force: a renewal, or a contract's term end.
    /// </summary>
    [JsonPropertyName("effective_date")]
    public required DateOnly EffectiveDate { get; init; }

    /// <summary>
    /// The same at a ramp's first step.
    /// </summary>
    [JsonPropertyName("first_step_amount")]
    public long? FirstStepAmount { get; init; }

    /// <summary>The <c>lines</c> property.</summary>
    [JsonPropertyName("lines")]
    public required IReadOnlyList<PriceChangeLine> Lines { get; init; }

    /// <summary>The <c>occurred_at</c> property.</summary>
    [JsonPropertyName("occurred_at")]
    public required DateTimeOffset OccurredAt { get; init; }

    /// <summary>
    /// Months in the billing period the amounts are of.
    /// </summary>
    [JsonPropertyName("period_months")]
    public required int PeriodMonths { get; init; }

    /// <summary>
    /// A ramp's first step, half of each price change, before <c>effective_date</c>.
    /// </summary>
    [JsonPropertyName("ramp_from")]
    public DateOnly? RampFrom { get; init; }

    /// <summary>The <c>rollout_id</c> property.</summary>
    [JsonPropertyName("rollout_id")]
    public required string RolloutId { get; init; }

    /// <summary>The <c>subscription_id</c> property.</summary>
    [JsonPropertyName("subscription_id")]
    public required string SubscriptionId { get; init; }

    /// <summary>The <c>id</c> property.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>The <c>timestamp</c> property.</summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>The <c>type</c> property.</summary>
    [JsonPropertyName("type")]
    public required EventType Type { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PriceChangeWebhookEvent? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AfterAmount, other.AfterAmount)
        && global::Meteroid.Equality.Equal(BeforeAmount, other.BeforeAmount)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(CustomerId, other.CustomerId)
        && global::Meteroid.Equality.Equal(EffectiveDate, other.EffectiveDate)
        && global::Meteroid.Equality.Equal(FirstStepAmount, other.FirstStepAmount)
        && global::Meteroid.Equality.Equal(Lines, other.Lines)
        && global::Meteroid.Equality.Equal(OccurredAt, other.OccurredAt)
        && global::Meteroid.Equality.Equal(PeriodMonths, other.PeriodMonths)
        && global::Meteroid.Equality.Equal(RampFrom, other.RampFrom)
        && global::Meteroid.Equality.Equal(RolloutId, other.RolloutId)
        && global::Meteroid.Equality.Equal(SubscriptionId, other.SubscriptionId)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Timestamp, other.Timestamp)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AfterAmount));
        hash.Add(global::Meteroid.Equality.Hash(BeforeAmount));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(CustomerId));
        hash.Add(global::Meteroid.Equality.Hash(EffectiveDate));
        hash.Add(global::Meteroid.Equality.Hash(FirstStepAmount));
        hash.Add(global::Meteroid.Equality.Hash(Lines));
        hash.Add(global::Meteroid.Equality.Hash(OccurredAt));
        hash.Add(global::Meteroid.Equality.Hash(PeriodMonths));
        hash.Add(global::Meteroid.Equality.Hash(RampFrom));
        hash.Add(global::Meteroid.Equality.Hash(RolloutId));
        hash.Add(global::Meteroid.Equality.Hash(SubscriptionId));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Timestamp));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
