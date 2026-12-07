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
/// A spend limit to set on the customer.
/// </summary>
public sealed partial record CreateSpendLimit
{
    /// <summary>
    /// <c>notify</c> when left out.
    /// </summary>
    [JsonPropertyName("action")]
    public SpendLimitAction? Action { get; init; }

    /// <summary>
    /// In minor units of the currency.
    /// </summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>
    /// An ISO 4217 currency the customer is billed in. A customer has one live limit per
    /// currency set by you, and one set by the customer.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// Whether the customer receives its alerts by email; by default, only for a limit
    /// <c>set_by</c> the customer.
    /// </summary>
    [JsonPropertyName("notify_customer")]
    public bool? NotifyCustomer { get; init; }

    /// <summary>
    /// <c>tenant</c> when left out; <c>customer</c> sets it on the customer's behalf, as if from the
    /// portal, so they can change it there.
    /// </summary>
    [JsonPropertyName("set_by")]
    public SpendLimitSetBy? SetBy { get; init; }

    /// <summary>
    /// Whole percents of the amount (1 to 1000, at most 10); 50, 80 and 100 when left out.
    /// Reaching the amount always sends an alert.
    /// </summary>
    [JsonPropertyName("threshold_percents")]
    public IReadOnlyList<string>? ThresholdPercents { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateSpendLimit? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Action, other.Action)
        && global::Meteroid.Equality.Equal(Amount, other.Amount)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(NotifyCustomer, other.NotifyCustomer)
        && global::Meteroid.Equality.Equal(SetBy, other.SetBy)
        && global::Meteroid.Equality.Equal(ThresholdPercents, other.ThresholdPercents)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Action));
        hash.Add(global::Meteroid.Equality.Hash(Amount));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(NotifyCustomer));
        hash.Add(global::Meteroid.Equality.Hash(SetBy));
        hash.Add(global::Meteroid.Equality.Hash(ThresholdPercents));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
