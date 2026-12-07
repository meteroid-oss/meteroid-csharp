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
/// The monthly recurring amounts of the subscriptions that move, in one currency.
/// </summary>
public sealed partial record RolloutTotal
{
    /// <summary>The <c>after_monthly_amount</c> property.</summary>
    [JsonPropertyName("after_monthly_amount")]
    public required long AfterMonthlyAmount { get; init; }

    /// <summary>
    /// In minor units, coupons taken off and usage aside.
    /// </summary>
    [JsonPropertyName("before_monthly_amount")]
    public required long BeforeMonthlyAmount { get; init; }

    /// <summary>The <c>currency</c> property.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>The <c>subscriptions</c> property.</summary>
    [JsonPropertyName("subscriptions")]
    public required long Subscriptions { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RolloutTotal? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AfterMonthlyAmount, other.AfterMonthlyAmount)
        && global::Meteroid.Equality.Equal(BeforeMonthlyAmount, other.BeforeMonthlyAmount)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Subscriptions, other.Subscriptions)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AfterMonthlyAmount));
        hash.Add(global::Meteroid.Equality.Hash(BeforeMonthlyAmount));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Subscriptions));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
