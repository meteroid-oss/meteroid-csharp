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
/// A wallet's balance (credit on account net of usage not invoiced yet) fell below one of its
/// low-balance thresholds. Amounts in minor units of the wallet.
/// </summary>
public sealed partial record WalletBalanceLowEventData
{
    /// <summary>
    /// The balance that crossed the threshold.
    /// </summary>
    [JsonPropertyName("balance")]
    public required long Balance { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// The balance any subscription can use, when only part of <c>balance</c> is.
    /// </summary>
    [JsonPropertyName("shared_balance")]
    public long? SharedBalance { get; init; }

    /// <summary>The <c>threshold</c> property.</summary>
    [JsonPropertyName("threshold")]
    public required long Threshold { get; init; }

    /// <summary>
    /// The wallet, as <c>GET /customers/{id}/wallets/{wallet}</c> reads it.
    /// </summary>
    [JsonPropertyName("wallet")]
    public required Wallet Wallet { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(WalletBalanceLowEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Balance, other.Balance)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(SharedBalance, other.SharedBalance)
        && global::Meteroid.Equality.Equal(Threshold, other.Threshold)
        && global::Meteroid.Equality.Equal(Wallet, other.Wallet)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Balance));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(SharedBalance));
        hash.Add(global::Meteroid.Equality.Hash(Threshold));
        hash.Add(global::Meteroid.Equality.Hash(Wallet));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
