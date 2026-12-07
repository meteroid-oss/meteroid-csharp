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
/// A rollout's price change on a subscription: its date, its prices before and after, and a
/// billing period's recurring amount before and after (coupons taken off, usage aside).
/// </summary>
public sealed partial record PriceChange
{
    /// <summary>The <c>after_amount</c> property.</summary>
    [JsonPropertyName("after_amount")]
    public long? AfterAmount { get; init; }

    /// <summary>
    /// In minor units; absent when the date is past what can be projected.
    /// </summary>
    [JsonPropertyName("before_amount")]
    public long? BeforeAmount { get; init; }

    /// <summary>
    /// ISO 4217: the prices' and the amounts'.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// When the whole change is in force: a renewal, or a contract's term end.
    /// </summary>
    [JsonPropertyName("effective_date")]
    public required DateOnly EffectiveDate { get; init; }

    /// <summary>
    /// A ramp's first step, in minor units.
    /// </summary>
    [JsonPropertyName("first_step_amount")]
    public long? FirstStepAmount { get; init; }

    /// <summary>The <c>lines</c> property.</summary>
    [JsonPropertyName("lines")]
    public required IReadOnlyList<PriceChangeLine> Lines { get; init; }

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

    /// <summary>
    /// The rollout's id.
    /// </summary>
    [JsonPropertyName("rollout")]
    public required string Rollout { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PriceChange? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AfterAmount, other.AfterAmount)
        && global::Meteroid.Equality.Equal(BeforeAmount, other.BeforeAmount)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(EffectiveDate, other.EffectiveDate)
        && global::Meteroid.Equality.Equal(FirstStepAmount, other.FirstStepAmount)
        && global::Meteroid.Equality.Equal(Lines, other.Lines)
        && global::Meteroid.Equality.Equal(PeriodMonths, other.PeriodMonths)
        && global::Meteroid.Equality.Equal(RampFrom, other.RampFrom)
        && global::Meteroid.Equality.Equal(Rollout, other.Rollout)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AfterAmount));
        hash.Add(global::Meteroid.Equality.Hash(BeforeAmount));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(EffectiveDate));
        hash.Add(global::Meteroid.Equality.Hash(FirstStepAmount));
        hash.Add(global::Meteroid.Equality.Hash(Lines));
        hash.Add(global::Meteroid.Equality.Hash(PeriodMonths));
        hash.Add(global::Meteroid.Equality.Hash(RampFrom));
        hash.Add(global::Meteroid.Equality.Hash(Rollout));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
