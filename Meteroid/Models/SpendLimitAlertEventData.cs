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
/// A customer's usage charges reached a percentage of a spend limit
/// (<c>spend_limit.threshold_reached</c>), the limit itself (<c>spend_limit.reached</c>), or fell back under
/// it (<c>spend_limit.cleared</c>). Amounts in minor units of <c>currency</c>. Meteroid never stops usage:
/// <c>action</c> says what the limit's owner wants your product to do.
/// </summary>
public sealed partial record SpendLimitAlertEventData
{
    /// <summary>The <c>action</c> property.</summary>
    [JsonPropertyName("action")]
    public required string Action { get; init; }

    /// <summary>The <c>amount</c> property.</summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>The <c>as_of</c> property.</summary>
    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    /// <summary>The <c>currency</c> property.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>The <c>exact</c> property.</summary>
    [JsonPropertyName("exact")]
    public required bool Exact { get; init; }

    /// <summary>
    /// When the earliest current billing period ends; absent without an active subscription.
    /// </summary>
    [JsonPropertyName("resets_at")]
    public DateOnly? ResetsAt { get; init; }

    /// <summary>The <c>set_by</c> property.</summary>
    [JsonPropertyName("set_by")]
    public required string SetBy { get; init; }

    /// <summary>
    /// Usage charges of the current billing periods, usage not invoiced yet included.
    /// </summary>
    [JsonPropertyName("spend")]
    public required long Spend { get; init; }

    /// <summary>The <c>spend_limit</c> property.</summary>
    [JsonPropertyName("spend_limit")]
    public required string SpendLimit { get; init; }

    /// <summary>
    /// The percent of the limit reached, <c>"100"</c> the limit itself.
    /// </summary>
    [JsonPropertyName("threshold_percent")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal ThresholdPercent { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SpendLimitAlertEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Action, other.Action)
        && global::Meteroid.Equality.Equal(Amount, other.Amount)
        && global::Meteroid.Equality.Equal(AsOf, other.AsOf)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(Exact, other.Exact)
        && global::Meteroid.Equality.Equal(ResetsAt, other.ResetsAt)
        && global::Meteroid.Equality.Equal(SetBy, other.SetBy)
        && global::Meteroid.Equality.Equal(Spend, other.Spend)
        && global::Meteroid.Equality.Equal(SpendLimit, other.SpendLimit)
        && global::Meteroid.Equality.Equal(ThresholdPercent, other.ThresholdPercent)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Action));
        hash.Add(global::Meteroid.Equality.Hash(Amount));
        hash.Add(global::Meteroid.Equality.Hash(AsOf));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(Exact));
        hash.Add(global::Meteroid.Equality.Hash(ResetsAt));
        hash.Add(global::Meteroid.Equality.Hash(SetBy));
        hash.Add(global::Meteroid.Equality.Hash(Spend));
        hash.Add(global::Meteroid.Equality.Hash(SpendLimit));
        hash.Add(global::Meteroid.Equality.Hash(ThresholdPercent));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
