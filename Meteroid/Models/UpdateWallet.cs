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
/// A merge patch of a wallet's settings: a field left out is unchanged. <c>null</c> clears the
/// thresholds, turns automatic top-up off (removing its terms) and returns the customer to the
/// unit's list price; an <c>auto_top_up</c> object replaces the terms whole.
/// </summary>
public sealed partial record UpdateWallet
{
    /// <summary>
    /// The terms of its automatic top-up, replaced whole; <c>null</c> turns it off and removes them.
    /// </summary>
    [JsonPropertyName("auto_top_up")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<AutoTopUpInput?>))]
    public MaybeUnset<AutoTopUpInput?> AutoTopUp { get; init; }

    /// <summary>
    /// Ascending, distinct, non-negative, at most 5.
    /// </summary>
    [JsonPropertyName("low_balance_thresholds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyList<long>?>))]
    public MaybeUnset<IReadOnlyList<long>?> LowBalanceThresholds { get; init; }

    /// <summary>
    /// Credit unit wallets: a decimal string, in major units of the customer's currency.
    /// </summary>
    [JsonPropertyName("unit_price")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetDecimalConverter<decimal?>))]
    public MaybeUnset<decimal?> UnitPrice { get; init; }

    /// <summary>
    /// What the customer's usage does once the credit runs out.
    /// </summary>
    [JsonPropertyName("usage_at_zero")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<UsageAtZero?>))]
    public MaybeUnset<UsageAtZero?> UsageAtZero { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UpdateWallet? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AutoTopUp, other.AutoTopUp)
        && global::Meteroid.Equality.Equal(LowBalanceThresholds, other.LowBalanceThresholds)
        && global::Meteroid.Equality.Equal(UnitPrice, other.UnitPrice)
        && global::Meteroid.Equality.Equal(UsageAtZero, other.UsageAtZero)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AutoTopUp));
        hash.Add(global::Meteroid.Equality.Hash(LowBalanceThresholds));
        hash.Add(global::Meteroid.Equality.Hash(UnitPrice));
        hash.Add(global::Meteroid.Equality.Hash(UsageAtZero));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
