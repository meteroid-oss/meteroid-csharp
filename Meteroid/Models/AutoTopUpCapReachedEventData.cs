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
/// A spending cap held back an automatic top-up. Amounts in minor units of <c>currency</c>.
/// </summary>
public sealed partial record AutoTopUpCapReachedEventData
{
    /// <summary>The <c>attempted_amount</c> property.</summary>
    [JsonPropertyName("attempted_amount")]
    public required long AttemptedAmount { get; init; }

    /// <summary>The <c>cap</c> property.</summary>
    [JsonPropertyName("cap")]
    public required long Cap { get; init; }

    /// <summary>
    /// The money the cap counts (ISO 4217): the customer's currency for a credit unit wallet.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// The cap's period: <c>daily</c> or <c>monthly</c>.
    /// </summary>
    [JsonPropertyName("period")]
    public required string Period { get; init; }

    /// <summary>The <c>period_end</c> property.</summary>
    [JsonPropertyName("period_end")]
    public required DateTimeOffset PeriodEnd { get; init; }

    /// <summary>The <c>period_start</c> property.</summary>
    [JsonPropertyName("period_start")]
    public required DateTimeOffset PeriodStart { get; init; }

    /// <summary>
    /// The wallet, with its automatic top-up, as <c>GET /customers/{id}/wallets/{wallet}</c> reads it.
    /// </summary>
    [JsonPropertyName("wallet")]
    public required Wallet Wallet { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(AutoTopUpCapReachedEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AttemptedAmount, other.AttemptedAmount)
        && global::Meteroid.Equality.Equal(Cap, other.Cap)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(Period, other.Period)
        && global::Meteroid.Equality.Equal(PeriodEnd, other.PeriodEnd)
        && global::Meteroid.Equality.Equal(PeriodStart, other.PeriodStart)
        && global::Meteroid.Equality.Equal(Wallet, other.Wallet)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AttemptedAmount));
        hash.Add(global::Meteroid.Equality.Hash(Cap));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(Period));
        hash.Add(global::Meteroid.Equality.Hash(PeriodEnd));
        hash.Add(global::Meteroid.Equality.Hash(PeriodStart));
        hash.Add(global::Meteroid.Equality.Hash(Wallet));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
